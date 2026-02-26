using MathNet.Numerics.IntegralTransforms;
using MQTTnet;
using MQTTnet.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestMQTTWindows.Models;
using System.Linq;
using System.Globalization;

// ScottPlot 4.1.71
// - FormsPlot อยู่ใน namespace ScottPlot  (ไม่ใช่ ScottPlot.WinForms)
// - ไม่มี ScottPlot.Plottables / ScottPlot.Color / Plot.Axes / Plot.Add.*
// - ใช้ plot.AddSignal / plot.AddBar / plot.AddVerticalLine
// - ปรับ axis ด้วย plot.SetAxisLimits / plot.AxisAuto / plot.AxisAutoY

namespace serial_FFT_plotter
{
    public partial class BlueOakPlotterForm : Form
    {
        volatile bool get_new_fft_frame = false;

        int serial_state = 0;
        int receive_data_size = 0;
        int receive_data_counter = 0;

        const int stream_buffer_size = 60000;  // ~30 sec @ 2000 SPS
        const int capture_buffer_size = 1024;
        const int fft_buffer_size = 1024;

        float[] stream_buffer = new float[stream_buffer_size];
        int stream_buffer_idx = 0;

        int capture_recieved_size = 0;
        float[] capture_buffer = new float[capture_buffer_size];
        int capture_line_idx = -1;
        int capture_line2_idx = -1;

        int FFT_recieved_size = 0;
        float[] FFT_buffer = new float[fft_buffer_size];

        int device_message_count = 0;
        int device_message_recieved_size = 0;
        byte[] device_message_buffer = new byte[256];

        float serial_buffer_data_float;
        UInt32 serial_buffer_data;

        List<float> record_data = new List<float>();
        int open_size = 1024;

        bool record_enable = false;
        int cursor_x = 0;
        int cursor_y = 0;
        bool cursor_mode = false;
        bool clear_FFT_flag = false;
        bool num_bar_draw = false;

        bool auto_export_data_enable = false;
        string prefix_filename_auto_export = "";
        int auto_export_counter = 0;

        int FFT_style = 0;
        bool use_FrFT = false;

        const int bt01_signal_size = 129;
        const int bt02_signal_size = 257;

        bool auto_explain_data_enable = false;
        aiexplainview explainview = new aiexplainview();

        // ── Streaming plot buffer ─────────────────────────────────────────────
        // ── Streaming: Circular buffer (O(1) write, ไม่ Array.Copy) ────────────
        // writeIdx วนรอบ, render ด้วย 2 SignalPlot ต่อกันเป็นเส้นต่อเนื่อง
        private double[] streamCircBuf = new double[stream_buffer_size];
        private int streamWriteIdx = 0;   // ตำแหน่ง write ถัดไป (circular)
        private int streamFillCount = 0;   // sample จริงที่มี (cap = stream_buffer_size)
        private readonly object streamLock = new object();

        // ScottPlot 4 plottable references
        // ใช้ 2 signal plot สำหรับ circular render (A=ส่วนใหม่, B=ส่วนเก่า)
        private ScottPlot.Plottable.SignalPlot streamSigA;
        private ScottPlot.Plottable.SignalPlot streamSigB;
        private ScottPlot.Plottable.SignalPlot captureSigPlot;
        private double[] capturePlotData = new double[capture_buffer_size];

        // Zoom guard
        private bool captureUserZoomed = false;
        private bool fftUserZoomed = false;
        private bool streamUserZoomed = false;

        // ── Capture history ring buffer ────────────────────────────────────────
        // เก็บ window ล่าสุด 5 อัน (FIFO ring)
        // writeHead  = ตำแหน่งที่จะ write ถัดไป (circular)
        // totalCount = จำนวนที่ได้รับมาตลอด session (ไม่ cap)
        // viewIdx    = 0-based index ใน ring ที่กำลังแสดง (0 = เก่าสุดที่มี)
        private const int MAX_CAPTURE_WINDOWS = 5;
        private float[][] captureHistory = new float[MAX_CAPTURE_WINDOWS][];
        private int[] captureHistorySize = new int[MAX_CAPTURE_WINDOWS];
        private int captureWriteHead = 0;   // ring write pointer
        private int captureCount = 0;   // จำนวน window ที่มีจริง (0-5)
        private int captureViewIdx = -1;  // index ใน ring ที่กำลังดูอยู่ (-1 = ยังไม่มี)

        // ── Producer-Consumer serial queue ────────────────────────────────────
        // DataReceived แค่ enqueue bytes (เร็วมาก, ไม่ block)
        // background thread แยก dequeue + process (ไม่ block UI ไม่ว่า data จะมาถล่มแค่ไหน)
        private readonly System.Collections.Concurrent.ConcurrentQueue<byte> _serialQueue
            = new System.Collections.Concurrent.ConcurrentQueue<byte>();
        private Thread _serialWorker;
        private volatile bool _serialWorkerRunning = false;

        // Y-range tracker: serial thread อัปเดต, UI thread อ่าน (ไม่ต้อง scan 60K จุด)
        private volatile float streamYMin = float.MaxValue;
        private volatile float streamYMax = float.MinValue;

        public BlueOakPlotterForm()
        {
            InitializeComponent();
            system_message_box.Alignment = ToolStripItemAlignment.Right;
        }

        // ── Axis short-number formatter ───────────────────────────────────────
        private static string ShortNumber(double v)
        {
            double a = Math.Abs(v);
            if (a >= 1e9) return (v / 1e9).ToString("0.##") + "G";
            if (a >= 1e6) return (v / 1e6).ToString("0.##") + "M";
            if (a >= 1e3) return (v / 1e3).ToString("0.##") + "K";
            return v.ToString("0.##");
        }

        private static void ApplyShortFormatter(ScottPlot.FormsPlot fp)
        {
            // ScottPlot 4.1.71: TickLabelFormat รับ Func<double, string>
            fp.Plot.YAxis.TickLabelFormat((double v) => ShortNumber(v));
        }

        // ── Attach zoom/pan config (ScottPlot 4 built-in) ────────────────────
        private void AttachUnlimitedZoom(ScottPlot.FormsPlot fp, System.Action onZoomed)
        {
            fp.Configuration.RightClickDragZoom = false;
            fp.Configuration.MiddleClickAutoAxis = false;
            fp.Configuration.ScrollWheelZoom = true;
            fp.Configuration.LeftClickDragPan = true;

            fp.MouseWheel += (s, e) => onZoomed?.Invoke();
            fp.MouseMove += (s, e) => { if (e.Button == MouseButtons.Left) onZoomed?.Invoke(); };
        }

        // ── Streaming plot ────────────────────────────────────────────────────
        private void Setup_StreamPlot()
        {
            formsPlot_stream.Plot.Clear();

            // SignalPlot A: ข้อมูลใหม่ล่าสุด (index 0..writeIdx-1)
            streamSigA = formsPlot_stream.Plot.AddSignal(streamCircBuf,
                color: System.Drawing.Color.FromArgb(255, 255, 140, 0));
            streamSigA.MinRenderIndex = 0;
            streamSigA.MaxRenderIndex = 0;

            // SignalPlot B: ข้อมูลเก่า (index writeIdx..end) วางทางซ้ายสุด
            streamSigB = formsPlot_stream.Plot.AddSignal(streamCircBuf,
                color: System.Drawing.Color.FromArgb(255, 255, 140, 0));
            streamSigB.MinRenderIndex = 0;
            streamSigB.MaxRenderIndex = 0;
            streamSigB.IsVisible = false;  // ซ่อนไว้จนกว่า buffer เต็ม

            ApplyShortFormatter(formsPlot_stream);
            AttachUnlimitedZoom(formsPlot_stream, () => streamUserZoomed = true);
            AttachUnlimitedZoom(formsPlot_capture, () => captureUserZoomed = true);
            AttachUnlimitedZoom(formsPlot_fft, () => fftUserZoomed = true);

            // ปิด auto-rescale เมื่อ Refresh — Y จะถูกกำหนดจาก UpdateStreamAxisLimits เท่านั้น
            formsPlot_stream.Plot.SetAxisLimits(0, stream_buffer_size, -1f, 1f);
            formsPlot_stream.Configuration.Quality = ScottPlot.Control.QualityMode.Low;
            formsPlot_stream.Refresh();
        }

        // ── Capture plot ──────────────────────────────────────────────────────

        // บันทึก capture_buffer ลง ring buffer แล้ว jump ไปดู window ล่าสุด
        private void Setup_CapturePlot()
        {
            int sz = capture_recieved_size > 0 ? capture_recieved_size : 0;
            if (sz == 0) return;

            // บันทึกลง ring (FIFO-5)
            if (captureHistory[captureWriteHead] == null ||
                captureHistory[captureWriteHead].Length < sz)
                captureHistory[captureWriteHead] = new float[sz];

            Array.Copy(capture_buffer, captureHistory[captureWriteHead], sz);
            captureHistorySize[captureWriteHead] = sz;

            captureWriteHead = (captureWriteHead + 1) % MAX_CAPTURE_WINDOWS;
            if (captureCount < MAX_CAPTURE_WINDOWS) captureCount++;

            // auto-jump ไปดู window ล่าสุดเสมอ
            captureViewIdx = captureCount - 1;
            captureUserZoomed = false;   // reset zoom เมื่อมี window ใหม่

            ShowCaptureWindow(captureViewIdx);
            UpdateWindowPageLabel();
        }

        // แสดง window index (0=เก่าสุด, captureCount-1=ใหม่สุด)
        private void ShowCaptureWindow(int viewIdx)
        {
            if (captureCount == 0 || viewIdx < 0 || viewIdx >= captureCount) return;

            // แปลง viewIdx → ring index
            // เก่าสุดอยู่ที่ (writeHead - captureCount + MAX) % MAX
            int oldestRingIdx = (captureWriteHead - captureCount + MAX_CAPTURE_WINDOWS) % MAX_CAPTURE_WINDOWS;
            int ringIdx = (oldestRingIdx + viewIdx) % MAX_CAPTURE_WINDOWS;

            int sz = captureHistorySize[ringIdx];
            if (sz == 0) return;

            if (capturePlotData.Length < sz)
                capturePlotData = new double[sz];
            for (int i = 0; i < sz; i++)
                capturePlotData[i] = captureHistory[ringIdx][i];

            formsPlot_capture.Plot.Clear();
            captureSigPlot = formsPlot_capture.Plot.AddSignal(
                capturePlotData,
                color: System.Drawing.Color.FromArgb(0, 0, 139));
            captureSigPlot.MaxRenderIndex = sz - 1;

            ApplyShortFormatter(formsPlot_capture);

            if (!captureUserZoomed)
                formsPlot_capture.Plot.AxisAuto();

            formsPlot_capture.Refresh();
        }

        private void UpdateWindowPageLabel()
        {
            string text = captureCount == 0
                ? "0/" + MAX_CAPTURE_WINDOWS
                : (captureViewIdx + 1) + "/" + captureCount;

            if (this.InvokeRequired)
                this.Invoke((System.Action)(() => WindowPage.Text = text));
            else
                WindowPage.Text = text;
        }

        // ── FFT plot ──────────────────────────────────────────────────────────
        private void Setup_FftPlot() { Update_FftPlot(); }

        private void Update_FftPlot()
        {
            formsPlot_fft.Plot.Clear();

            // White background
            formsPlot_fft.Plot.Style(
                figureBackground: System.Drawing.Color.White,
                dataBackground: System.Drawing.Color.White,
                grid: System.Drawing.Color.LightGray,
                tick: System.Drawing.Color.Black,
                axisLabel: System.Drawing.Color.Black,
                titleLabel: System.Drawing.Color.Black);

            int sz = FFT_recieved_size > 0 ? FFT_recieved_size / 2 : 0;
            if (sz < 2) { formsPlot_fft.Refresh(); return; }

            bool useLog = fFTLogScaleToolStripMenuItem.Checked;

            if (FFT_style == 0) // bar style
            {
                double[] positions = new double[sz - 2];
                double[] values = new double[sz - 2];
                for (int i = 2; i < sz; i++)
                {
                    positions[i - 2] = i;
                    values[i - 2] = useLog
                        ? Math.Log(Math.Max(FFT_buffer[i], 1e-6))
                        : FFT_buffer[i];
                }
                var bars = formsPlot_fft.Plot.AddBar(values, positions,
                    color: System.Drawing.Color.Black);
                bars.BarWidth = 1.0;
            }
            else // line style
            {
                double[] vals = new double[sz - 2];
                for (int i = 2; i < sz; i++)
                    vals[i - 2] = useLog
                        ? Math.Log(Math.Max(FFT_buffer[i], 1e-6))
                        : FFT_buffer[i];

                var sig = formsPlot_fft.Plot.AddSignal(vals,
                    color: System.Drawing.Color.Black);
                sig.OffsetX = 2;
            }

            if (markIndex129BT01BT02ToolStripMenuItem.Checked)
                formsPlot_fft.Plot.AddVerticalLine(129,
                    color: System.Drawing.Color.Magenta, width: 1);

            if (markIndex257BT030BT04ToolStripMenuItem.Checked)
                formsPlot_fft.Plot.AddVerticalLine(257,
                    color: System.Drawing.Color.FromArgb(255, 68, 68), width: 1);

            ApplyShortFormatter(formsPlot_fft);

            if (!fftUserZoomed)
                formsPlot_fft.Plot.AxisAuto();

            formsPlot_fft.Refresh();
        }

        // ── Serial port helpers ───────────────────────────────────────────────
        private void button3_Click(object sender, EventArgs e)
        {
            serial_port_name_box.Items.Clear();
            foreach (string port in SerialPort.GetPortNames())
                serial_port_name_box.Items.Add(port);
        }

        private void serialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            // แค่ enqueue — เร็วมาก ไม่ block DataReceived thread เลย
            int n = serialPort.BytesToRead;
            byte[] data = new byte[n];
            serialPort.Read(data, 0, n);
            foreach (byte b in data)
                _serialQueue.Enqueue(b);
        }

        // background thread: dequeue + process — แยกจาก UI และ DataReceived
        private void SerialWorkerLoop()
        {
            while (_serialWorkerRunning)
            {
                if (_serialQueue.TryDequeue(out byte b))
                    process_serial(b);
                else
                    Thread.Sleep(1);   // ไม่มีข้อมูล → หยุดพักสั้นๆ ไม่กิน CPU
            }
        }

        private void process_serial(byte data)
        {
            if (serial_state == 0)
            {
                if ((data & 0xF0) == 0x40) { serial_state = 1; serial_buffer_data = 0; }
                if ((data & 0xF0) == 0x50) { serial_state = 20; }
                if ((data & 0xF0) == 0x60) { serial_state = 30; }
                if ((data & 0xF0) == 0x70) { serial_state = 40; }
            }
            else if (serial_state >= 1 && serial_state <= 4)
            {
                serial_buffer_data |= (UInt32)data << ((4 - serial_state) * 8);
                if (serial_state == 4)
                {
                    serial_buffer_data_float = BitConverter.ToSingle(
                        BitConverter.GetBytes(serial_buffer_data), 0);

                    if (record_enable)
                        record_data.Add(serial_buffer_data_float);

                    stream_buffer[stream_buffer_idx] = serial_buffer_data_float;
                    stream_buffer_idx = (stream_buffer_idx + 1) % stream_buffer_size;

                    // O(1) circular write — ไม่ Array.Copy เลย
                    streamCircBuf[streamWriteIdx] = serial_buffer_data_float;
                    streamWriteIdx = (streamWriteIdx + 1) % stream_buffer_size;
                    if (streamFillCount < stream_buffer_size) streamFillCount++;

                    // Track Y range — reset ทุกครั้งที่ writeIdx วนกลับมาที่ 0 (รอบใหม่)
                    if (streamWriteIdx == 0)
                    {
                        streamYMin = serial_buffer_data_float;
                        streamYMax = serial_buffer_data_float;
                    }
                    else
                    {
                        if (serial_buffer_data_float < streamYMin) streamYMin = serial_buffer_data_float;
                        if (serial_buffer_data_float > streamYMax) streamYMax = serial_buffer_data_float;
                    }

                    serial_state = -1;
                }
                serial_state++;
            }
            else if (serial_state == 20)
            {
                receive_data_size = (int)Math.Pow(2, data);
                capture_recieved_size = receive_data_size;
                receive_data_counter = 0;
                serial_buffer_data = 0;
                serial_state = 21;
            }
            else if (serial_state == 21)
            {
                serial_buffer_data |= (UInt32)data << ((3 - (receive_data_counter % 4)) * 8);
                if (receive_data_counter % 4 == 3)
                {
                    if (receive_data_counter / 4 < capture_buffer.Length)
                        capture_buffer[receive_data_counter / 4] =
                            BitConverter.ToSingle(BitConverter.GetBytes(serial_buffer_data), 0);
                    else
                        serial_state = 0;
                    serial_buffer_data = 0;
                }
                receive_data_counter++;
                if ((receive_data_counter / 4) >= receive_data_size)
                {
                    if (capture_recieved_size > 0)
                    {
                        if (this.InvokeRequired)
                            this.Invoke((System.Action)Setup_CapturePlot);
                        else
                            Setup_CapturePlot();

                        if (auto_export_data_enable)
                            AutoExportCapture();
                    }
                    serial_state = 0;
                    serial_buffer_data = 0;
                }
            }
            else if (serial_state == 30)
            {
                receive_data_size = (int)Math.Pow(2, data);
                FFT_recieved_size = receive_data_size;
                receive_data_counter = 0;
                serial_buffer_data = 0;
                serial_state = 31;
            }
            else if (serial_state == 31)
            {
                serial_buffer_data |= (UInt32)data << ((3 - (receive_data_counter % 4)) * 8);
                if (receive_data_counter % 4 == 3)
                {
                    if (receive_data_counter / 4 < FFT_buffer.Length)
                        FFT_buffer[receive_data_counter / 4] =
                            BitConverter.ToSingle(BitConverter.GetBytes(serial_buffer_data), 0);
                    else
                        serial_state = 0;
                    serial_buffer_data = 0;
                }
                receive_data_counter++;
                if ((receive_data_counter / 4) >= receive_data_size)
                {
                    if (FFT_recieved_size > 0)
                    {
                        if (this.InvokeRequired)
                            this.Invoke((System.Action)Update_FftPlot);
                        else
                            Update_FftPlot();

                        if (auto_explain_data_enable)
                            Task.Run(() => inference_from_serial());
                    }
                    serial_state = 0;
                    serial_buffer_data = 0;
                    get_new_fft_frame = true;
                }
            }
            else if (serial_state == 40)
            {
                receive_data_size = data;
                device_message_recieved_size = receive_data_size;
                receive_data_counter = 0;
                serial_state = 41;
            }
            else if (serial_state == 41)
            {
                device_message_buffer[receive_data_counter] = data;
                receive_data_counter++;
                if (receive_data_counter >= device_message_recieved_size)
                {
                    device_message_count++;
                    string message = device_message_count + " : " +
                        Encoding.ASCII.GetString(device_message_buffer, 0, receive_data_counter);

                    if (this.InvokeRequired)
                        this.Invoke((System.Action)(() => device_message_box.Text = message));
                    else
                        device_message_box.Text = message;

                    serial_state = 0;
                }
            }
        }

        // ── Auto-export ───────────────────────────────────────────────────────
        private void AutoExportCapture()
        {
            bool save_require = true;
            if (askBeforeSaveToolStripMenuItem.Checked)
            {
                var dr = MessageBox.Show("Do you want to save this signal",
                    "Save file confirm", MessageBoxButtons.YesNo);
                if (dr != DialogResult.Yes) save_require = false;
            }
            if (!save_require) return;

            string dir = Path.GetDirectoryName(auto_export_save_dialog.FileName);
            string stem = Path.GetFileNameWithoutExtension(auto_export_save_dialog.FileName);
            string save_file_name = Path.Combine(dir, stem + auto_export_counter.ToString("D5") + ".csv");
            while (File.Exists(save_file_name)) auto_export_counter++;

            using (var sw = new StreamWriter(save_file_name))
                sw.Write(string.Join(",",
                    Enumerable.Range(0, capture_recieved_size)
                              .Select(i => capture_buffer[i].ToString())));

            if (exportBT01BT02ToolStripMenuItem.Checked)
            {
                string bt01Path = Path.Combine(dir, stem + auto_export_counter.ToString("D5") + "_bt01.csv");
                using (var sw = new StreamWriter(bt01Path))
                    sw.Write(string.Join(",",
                        Enumerable.Range(0, bt01_signal_size)
                                  .Select(i => FFT_buffer[i].ToString())));

                string bt02Path = Path.Combine(dir, stem + auto_export_counter.ToString("D5") + "_bt02.csv");
                using (var sw = new StreamWriter(bt02Path))
                    sw.Write(string.Join(",",
                        Enumerable.Range(0, bt02_signal_size)
                                  .Select(i => (FFT_buffer[i] + bt01_signal_size).ToString())));
            }

            system_message_box.Text = save_file_name + " saved!";
            auto_export_counter++;
        }

        // ── Form load ─────────────────────────────────────────────────────────
        private void Form1_Load(object sender, EventArgs e)
        {
            serial_port_name_box.Items.Clear();
            foreach (string port in SerialPort.GetPortNames())
                serial_port_name_box.Items.Add(port);

            serial_port_baud_box.SelectedIndex = 3;

            Setup_StreamPlot();
            Setup_FftPlot();
            stream_draw_timer.Interval = 200;   // 5fps — เบาพอสำหรับ streaming display
            stream_draw_timer.Start();
            LayoutGraphs();
            WindowPage.Text = "0/" + MAX_CAPTURE_WINDOWS;   // label เริ่มต้น

            formsPlot_stream.DoubleClick += (s, e2) => {
                streamUserZoomed = false;
                UpdateStreamAxisLimits();
                formsPlot_stream.Refresh();
            };
            formsPlot_capture.DoubleClick += (s, e2) => {
                captureUserZoomed = false;
                formsPlot_capture.Plot.AxisAuto();
                formsPlot_capture.Refresh();
            };
            formsPlot_fft.DoubleClick += (s, e2) => {
                fftUserZoomed = false;
                formsPlot_fft.Plot.AxisAuto();
                formsPlot_fft.Refresh();
            };

            // cleanup เมื่อปิด form
            this.FormClosing += (s, e2) => {
                _serialWorkerRunning = false;
                stream_draw_timer.Stop();
                if (serialPort.IsOpen) serialPort.Close();
            };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
            {
                // Disconnect
                _serialWorkerRunning = false;
                serialPort.Close();
                button1.Text = "Connect";
                button1.BackColor = SystemColors.Control;
                return;
            }

            serialPort.BaudRate = int.Parse(
                serial_port_baud_box.Items[serial_port_baud_box.SelectedIndex].ToString());
            serialPort.PortName = (string)serial_port_name_box.SelectedItem;
            serialPort.Open();

            // Start background serial worker
            _serialWorkerRunning = true;
            _serialWorker = new Thread(SerialWorkerLoop)
            {
                IsBackground = true,
                Name = "SerialWorker",
                Priority = ThreadPriority.AboveNormal
            };
            _serialWorker.Start();

            button1.Text = "Disconnect";
            button1.BackColor = System.Drawing.Color.LightCoral;
        }

        private void UpdateStreamAxisLimits()
        {
            int fill = streamFillCount;   // volatile — ไม่ต้อง lock
            int wIdx = streamWriteIdx;

            if (fill == 0) return;

            if (fill < stream_buffer_size)
            {
                // Phase 1: ยังไม่เต็ม — แสดงแค่ A (index 0..fill-1)
                streamSigA.MinRenderIndex = 0;
                streamSigA.MaxRenderIndex = fill - 1;
                streamSigA.OffsetX = 0;
                streamSigB.IsVisible = false;
            }
            else
            {
                // Phase 2: buffer เต็ม
                // ScottPlot 4: index i วาดที่ X = i + OffsetX
                // SigB = wIdx..end  ต้องการให้วาดที่ X = 0..lenB-1
                //   → OffsetX = -wIdx
                // SigA = 0..wIdx-1  ต้องการให้วาดที่ X = lenB..end
                //   → OffsetX = lenB  (เพราะ index 0 + lenB = lenB)
                int lenB = stream_buffer_size - wIdx;

                streamSigB.MinRenderIndex = wIdx;
                streamSigB.MaxRenderIndex = stream_buffer_size - 1;
                streamSigB.OffsetX = -wIdx;          // ← ชดเชย index ให้เริ่มที่ X=0
                streamSigB.IsVisible = true;

                if (wIdx > 0)
                {
                    streamSigA.MinRenderIndex = 0;
                    streamSigA.MaxRenderIndex = wIdx - 1;
                    streamSigA.OffsetX = lenB;        // ← ต่อจาก B
                    streamSigA.IsVisible = true;
                }
                else
                {
                    streamSigA.IsVisible = false;
                }
            }

            if (!streamUserZoomed)
            {
                // ใช้ค่า min/max ที่ track ไว้แล้ว — ไม่ต้อง scan array 60K จุด
                float yMin = streamYMin;
                float yMax = streamYMax;

                // ยังไม่มีข้อมูล หรือค่าเท่ากัน → ใช้ default
                if (yMin == float.MaxValue || yMax == float.MinValue || yMin >= yMax)
                {
                    yMin = -1f; yMax = 1f;
                }

                float pad = (yMax - yMin) * 0.1f;
                if (pad < 1f) pad = 1f;

                // แสดง window ล่าสุด scroll ตามข้อมูล (ไม่ fix ที่ 0..60000)
                int windowSize = 2000;  // แสดงข้อมูล ~1 วิ (2000 SPS)
                int xMax = fill;
                int xMin = Math.Max(0, xMax - windowSize);
                formsPlot_stream.Plot.SetAxisLimitsX(xMin, xMax);
                formsPlot_stream.Plot.SetAxisLimitsY(yMin - pad, yMax + pad);
            }
        }

        private bool _streamRendering = false;   // guard: ข้าม tick ถ้า render ยังไม่เสร็จ

        private void stream_draw_timer_Tick(object sender, EventArgs e)
        {
            if (_streamRendering) return;   // render รอบก่อนยังไม่เสร็จ → ข้ามไป
            _streamRendering = true;
            try
            {
                UpdateStreamAxisLimits();
                formsPlot_stream.Refresh();
            }
            finally
            {
                _streamRendering = false;
            }
        }

        // ── Legacy Paint handlers ─────────────────────────────────────────────
        private void capture_pic_Paint(object sender, PaintEventArgs e)
        {
            Pen base_line_pen = new Pen(Brushes.DarkGreen, 1.0F);
            float max = 0, min = 0, bound;

            for (int i = 0; i < capture_recieved_size; i++)
            {
                if (capture_buffer[i] > 0 && capture_buffer[i] > max) max = capture_buffer[i];
                if (capture_buffer[i] < 0 && capture_buffer[i] < min) min = capture_buffer[i];
            }
            bound = Math.Max(Math.Abs(max), Math.Abs(min)) * 1.2F;

            float base_line_y = formsPlot_capture.Height / 2;
            float multiplier = bound > 0 ? base_line_y / bound : 1f;

            e.Graphics.DrawLine(base_line_pen, 0, base_line_y, formsPlot_capture.Width, base_line_y);

            float last_y = 0;
            for (int i = 0; i < capture_recieved_size; i++)
            {
                float draw_y = base_line_y + capture_buffer[i] * multiplier;
                draw_y = Math.Max(-500, Math.Min(500, draw_y));
                if (i > 0)
                    e.Graphics.DrawLine(Pens.Cyan, i - 1, last_y, i, draw_y);
                last_y = draw_y;
            }

            e.Graphics.DrawString("min =" + min.ToString("F4"), DefaultFont,
                Brushes.LightGreen, 10, formsPlot_capture.Height - 30);
            e.Graphics.DrawString("max =" + max.ToString("F4"), DefaultFont,
                Brushes.LightGreen, 10, 10);

            if (capture_line_idx >= 0)
                e.Graphics.DrawLine(Pens.Magenta, capture_line_idx, 0,
                    capture_line_idx, formsPlot_capture.Height);
            if (capture_line2_idx >= 0)
                e.Graphics.DrawLine(Pens.Red, capture_line2_idx, 0,
                    capture_line2_idx, formsPlot_capture.Height);
        }

        private void FFT_pic_Paint(object sender, PaintEventArgs e)
        {
            if (clear_FFT_flag) { e.Graphics.Clear(System.Drawing.Color.Black); clear_FFT_flag = false; }

            float max = 0; int max_idx = 0;
            for (int i = 2; i < FFT_recieved_size; i++)
                if (FFT_buffer[i] > max) { max = FFT_buffer[i]; max_idx = i; }
            if (max < 1e-6f) max = 1e-6f;

            bool logScale = fFTLogScaleToolStripMenuItem.Checked;
            if (logScale) max = (float)Math.Log(max);

            float base_y = formsPlot_fft.Height - 10;
            float mult = base_y / max;

            e.Graphics.DrawLine(Pens.Gray, 0, base_y, formsPlot_fft.Width, base_y);

            if (FFT_style == 0)
            {
                for (int i = 2; i < open_size / 2; i++)
                {
                    float y = base_y - (logScale
                        ? (float)Math.Log(FFT_buffer[i]) * mult
                        : FFT_buffer[i] * mult);
                    y = Math.Max(-1080, Math.Min(1080, y));
                    e.Graphics.DrawLine(Pens.LightBlue, i, y, i, formsPlot_fft.Height);
                }
                if (markIndex129BT01BT02ToolStripMenuItem.Checked)
                    e.Graphics.DrawLine(Pens.Magenta, 129, 0, 129, formsPlot_fft.Height);
            }
            else
            {
                float last_y = base_y - (logScale
                    ? (float)Math.Log(FFT_buffer[0]) * mult
                    : FFT_buffer[0] * mult);
                for (int i = 1; i < open_size / 2; i++)
                {
                    float y = base_y - (logScale
                        ? (float)Math.Log(FFT_buffer[i]) * mult
                        : FFT_buffer[i] * mult);
                    y = Math.Max(-1080, Math.Min(1080, y));
                    e.Graphics.DrawLine(Pens.LightBlue, i * 2, y, (i - 1) * 2, last_y);
                    last_y = y;
                }
                if (markIndex129BT01BT02ToolStripMenuItem.Checked)
                    e.Graphics.DrawLine(Pens.Magenta, 258, 0, 258, formsPlot_fft.Height);
            }

            e.Graphics.DrawString("max =" + max.ToString("F4") + " idx -> [" + max_idx + "]",
                DefaultFont, Brushes.Pink, 10, 10);

            if (cursor_mode)
            {
                var ra = new StringFormat { Alignment = StringAlignment.Far };
                e.Graphics.DrawString($"(x -> {cursor_x}, y -> {cursor_y})",
                    DefaultFont, Brushes.Pink, formsPlot_fft.Width - 50, 12, ra);
                e.Graphics.DrawString($"(Frequency -> {cursor_x} Hz)",
                    DefaultFont, Brushes.Pink, formsPlot_fft.Width - 50, 24, ra);
                if (cursor_x <= open_size / 2)
                    e.Graphics.DrawString($"(Magnitude -> {FFT_buffer[cursor_x]})",
                        DefaultFont, Brushes.Pink, formsPlot_fft.Width - 50, 36, ra);
                e.Graphics.DrawLine(Pens.LightGreen, cursor_x - 10, cursor_y, cursor_x + 10, cursor_y);
                e.Graphics.DrawLine(Pens.LightGreen, cursor_x, cursor_y - 10, cursor_x, cursor_y + 10);
            }
        }

        // ── MQTT ──────────────────────────────────────────────────────────────
        float[] mqtt_capture_buffer;
        float[] mqtt_FFT_buffer;
        string mqtt_FFT_message;
        string mqtt_capture_message;

        private async void TimerCallback(Object o)
        {
            Console.WriteLine("In TimerCallback: " + DateTime.Now);
            if (!get_new_fft_frame) return;

            mqtt_capture_buffer = new float[512];
            mqtt_FFT_buffer = new float[512];
            Array.Copy(FFT_buffer, mqtt_FFT_buffer, 512);
            Array.Copy(capture_buffer, mqtt_capture_buffer, 512);

            mqtt_FFT_message = "[" + string.Join(",", mqtt_FFT_buffer.Select(v => v.ToString("0.0"))) + "]";
            mqtt_capture_message = "[" + string.Join(",", mqtt_capture_buffer.Select(v => v.ToString("0.0"))) + "]";

            get_new_fft_frame = false;
            await publish();
        }

        public async Task publish()
        {
            var mqttFactory = new MqttFactory();
            using (var mqttClient = mqttFactory.CreateMqttClient())
            {
                var opts = new MqttClientOptionsBuilder()
                    .WithTcpServer("iot.nipa.cloud")
                    .WithClientId("FFT_32")
                    .WithCredentials("FFT_32", "")
                    .Build();

                await mqttClient.ConnectAsync(opts, CancellationToken.None);

                var payload = new ThingsBoardTelemetryData
                {
                    Ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
                    Values = new BlueOakTelemetryData
                    {
                        TData = mqtt_capture_message,
                        FData = mqtt_FFT_message
                    }
                };

                var msg = new MqttApplicationMessageBuilder()
                    .WithTopic("v1/devices/me/telemetry")
                    .WithPayload(JsonSerializer.Serialize(payload))
                    .Build();

                await mqttClient.PublishAsync(msg, CancellationToken.None);
                await mqttClient.DisconnectAsync();
                Console.WriteLine("MQTT message published.");
            }
        }

        // ── Record / Save / Load ──────────────────────────────────────────────
        private void button4_Click(object sender, EventArgs e)
        {
            record_data = new List<float>();
            button4.Enabled = false;
            button5.Enabled = true;
            record_enable = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            record_enable = false;

            var fmt_form = new saving_form();
            saveFileDialog1.FileName =
                fmt_form.ShowDialog() == DialogResult.OK ? fmt_form.file_name : "datapoint";

            if (saveFileDialog1.ShowDialog() != DialogResult.OK) return;

            using (var sw = new StreamWriter(saveFileDialog1.FileName, true, Encoding.ASCII))
                foreach (var v in record_data)
                    sw.WriteLine(v.ToString());

            int cnt = record_data.Count;
            record_data.Clear();
            MessageBox.Show($"export {cnt} data point completed!");

            button4.Enabled = true;
            button5.Enabled = false;
        }

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e) { }

        private void button6_Click(object sender, EventArgs e)
        {
            record_data = new List<float>();
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;

            using (var sr = new StreamReader(openFileDialog1.FileName))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                    if (float.TryParse(line, out float v)) record_data.Add(v);
            }
            MessageBox.Show($"import {record_data.Count} data point completed!");
            stream_draw_timer.Enabled = false;

            track_bar_num.Value = 0;
            track_bar_num.Maximum = record_data.Count > open_size
                ? record_data.Count - open_size : 0;
            sampling_selected_max_text.Text = "max(" + (record_data.Count - open_size) + ")";

            button7.Enabled = true;
            trackBar1.Enabled = true;
            track_bar_num.Enabled = true;
            num_bar_draw = true;

            trackBar1.Value = 0;
            move_track_bar(0, open_size);

            capture_recieved_size = capture_buffer_size;
            float mult = (float)record_data.Count / capture_buffer_size;
            for (int i = 0; i < capture_buffer_size; i++)
            {
                int idx = (int)(mult * i);
                capture_buffer[i] = idx < record_data.Count ? record_data[idx] : 0;
            }
            formsPlot_capture.Refresh();
        }

        void move_track_bar(int pos, int size)
        {
            int start_idx = record_data.Count < size
                ? 0
                : (int)((record_data.Count - size) * ((float)pos / trackBar1.Maximum));

            for (int i = 0; i < size; i++)
                stream_buffer[i] = (start_idx + i < record_data.Count)
                    ? record_data[start_idx + i] : 0;

            num_bar_draw = false;
            track_bar_num.Value = start_idx;
            num_bar_draw = true;

            stream_buffer_idx = -1;
            capture_line_idx = (int)((float)start_idx / record_data.Count * stream_buffer_size);
            capture_line2_idx = (int)((float)(start_idx + size) / record_data.Count * stream_buffer_size);
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            move_track_bar(trackBar1.Value, open_size);
            formsPlot_capture.Refresh();
        }

        private void streamming_max_box_ValueChanged(object sender, EventArgs e)
        {
            double maxVal = (double)streamming_max_box.Value;
            if (maxVal > 0)
            {
                formsPlot_stream.Plot.SetAxisLimitsY(-maxVal, maxVal);
                streamUserZoomed = true;
                formsPlot_stream.Refresh();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Complex[] buf = new Complex[open_size];
            for (int i = 0; i < open_size; i++) buf[i] = stream_buffer[i];
            Fourier.Forward(buf, FourierOptions.Default);
            for (int i = 0; i < open_size; i++) FFT_buffer[i] = (float)buf[i].Magnitude;
            FFT_recieved_size = open_size;
            cursor_mode = true;
            Update_FftPlot();
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }

        private void SetSizeRadio(int size)
        {
            open_size = size;
            move_track_bar(trackBar1.Value, open_size);
            track_bar_num.Maximum = record_data.Count > open_size
                ? record_data.Count - open_size : 0;
            sampling_selected_max_text.Text = "max(" + (record_data.Count - open_size) + ")";
            clear_FFT_flag = false;
            formsPlot_capture.Refresh();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e) { SetSizeRadio(1024); }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { SetSizeRadio(512); }
        private void radioButton3_CheckedChanged(object sender, EventArgs e) { SetSizeRadio(256); }
        private void radioButton4_CheckedChanged(object sender, EventArgs e) { SetSizeRadio(128); }

        private void FFT_pic_MouseMove(object sender, MouseEventArgs e)
        {
            if (!cursor_mode) return;
            cursor_x = e.X; cursor_y = e.Y;
            formsPlot_fft.Refresh();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (saveFileDialog2.ShowDialog() != DialogResult.OK) return;
            using (var sw = new StreamWriter(saveFileDialog2.FileName, true, Encoding.ASCII))
                for (int i = 0; i < open_size; i++) sw.WriteLine(stream_buffer[i].ToString());
            MessageBox.Show($"export {open_size} data point completed!");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (saveFileDialog3.ShowDialog() != DialogResult.OK) return;
            using (var sw = new StreamWriter(saveFileDialog3.FileName, true, Encoding.ASCII))
                for (int i = 0; i < open_size; i++) sw.WriteLine(FFT_buffer[i].ToString());
            MessageBox.Show($"export {open_size} data point completed!");
        }

        private void button10_Click(object sender, EventArgs e)
        {
            record_data = new List<float>();
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;

            using (var sr = new StreamReader(openFileDialog1.FileName))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                    if (float.TryParse(line, out float v)) record_data.Add(v);
            }
            MessageBox.Show($"import {record_data.Count} FFT data point completed!");

            for (int i = 0; i < record_data.Count; i++) FFT_buffer[i] = record_data[i];
            FFT_recieved_size = open_size;
            cursor_mode = true;
            Update_FftPlot();
        }

        private void button2_Click(object sender, EventArgs e) { }

        private void track_bar_num_ValueChanged(object sender, EventArgs e)
        {
            if (!num_bar_draw) return;
            int start_idx = (int)track_bar_num.Value;
            for (int i = 0; i < open_size; i++)
                stream_buffer[i] = (start_idx + i < record_data.Count)
                    ? record_data[start_idx + i] : 0;

            stream_buffer_idx = -1;
            capture_line_idx = (int)((float)start_idx / record_data.Count * stream_buffer_size);
            capture_line2_idx = (int)((float)(start_idx + open_size) / record_data.Count * stream_buffer_size);
            formsPlot_capture.Refresh();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (!auto_export_data_enable)
            {
                if (auto_export_save_dialog.ShowDialog() == DialogResult.OK)
                {
                    prefix_filename_auto_export = auto_export_save_dialog.FileName;
                    auto_export_counter = 0;
                    auto_export_data_enable = true;
                    auto_export_but.BackColor = System.Drawing.Color.LightGreen;
                }
            }
            else
            {
                auto_export_data_enable = false;
                auto_export_but.BackColor = SystemColors.Control;
            }
        }

        private void ToggleFFTStyle()
        {
            FFT_style = FFT_style == 0 ? 1 : 0;
            switchFFTStylebarToolStripMenuItem.Text = FFT_style == 0
                ? "switch FFT style (bar)" : "switch FFT style (graph)";
            Update_FftPlot();
        }

        private void button2_Click_2(object sender, EventArgs e) { ToggleFFTStyle(); }
        private void switchFFTStylebarToolStripMenuItem_Click(object s, EventArgs e) { ToggleFFTStyle(); }
        private void fft_log_scale_but_CheckedChanged(object sender, EventArgs e) { Update_FftPlot(); }
        private void mark_index_129_but_CheckedChanged(object sender, EventArgs e) { Update_FftPlot(); }

        private void openDataFileToolStripMenuItem_Click(object sender, EventArgs e) { button6_Click(null, null); }
        private void openFFTFileToolStripMenuItem_Click(object sender, EventArgs e) { button10_Click(null, null); }
        private void cropDataToolStripMenuItem_Click(object sender, EventArgs e) { button8_Click(null, null); }
        private void saveFFTFileToolStripMenuItem_Click(object sender, EventArgs e) { button9_Click(null, null); }
        private void toolStripMenuItem2_Click(object sender, EventArgs e) { radioButton1_CheckedChanged(null, null); }
        private void toolStripMenuItem3_Click(object sender, EventArgs e) { radioButton2_CheckedChanged(null, null); }
        private void toolStripMenuItem4_Click(object sender, EventArgs e) { radioButton3_CheckedChanged(null, null); }
        private void toolStripMenuItem5_Click(object sender, EventArgs e) { radioButton4_CheckedChanged(null, null); }

        private void fFTLogScaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fFTLogScaleToolStripMenuItem.Checked = !fFTLogScaleToolStripMenuItem.Checked;
            Update_FftPlot();
        }

        private void markIndex129BT01BT02ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            markIndex129BT01BT02ToolStripMenuItem.Checked = !markIndex129BT01BT02ToolStripMenuItem.Checked;
            Update_FftPlot();
        }

        private void markIndex257BT030BT04ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            markIndex257BT030BT04ToolStripMenuItem.Checked = !markIndex257BT030BT04ToolStripMenuItem.Checked;
            Update_FftPlot();
        }

        // ── AI inference ──────────────────────────────────────────────────────
        private void SetaiMessage(string message)
        {
            if (this.InvokeRequired)
                this.Invoke((System.Action)(() => ai_message_box.Text = message));
            else
                ai_message_box.Text = message;
        }

        private void inferenceUsingBTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (csv_opener.ShowDialog() != DialogResult.OK) return;
            double[] inputData = File.ReadAllLines(csv_opener.FileName)[0]
                .Split(',').Select(s => double.Parse(s, CultureInfo.InvariantCulture)).ToArray();

            double p = Predict(inputData,
                Bio_ModelWeights.ScalerMean, Bio_ModelWeights.ScalerScale,
                Bio_ModelWeights.W0, Bio_ModelWeights.B0,
                Bio_ModelWeights.W1, Bio_ModelWeights.B1,
                Bio_ModelWeights.W2, Bio_ModelWeights.B2);
            SetaiMessage($"bio Inference result: [{1 - p},{p}]");

            for (int i = 0; i < Math.Min(258, inputData.Length); i++)
                FFT_buffer[i] = (float)inputData[i];
            open_size = 1024; FFT_recieved_size = 1024;
            Update_FftPlot();
        }

        private void inferenceUsingBTFallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (csv_opener.ShowDialog() != DialogResult.OK) return;
            double[] inputData = File.ReadAllLines(csv_opener.FileName)[0]
                .Split(',').Select(s => double.Parse(s, CultureInfo.InvariantCulture)).ToArray();

            double[] sel = new double[123];
            Array.Copy(inputData, 0, sel, 0, 20);
            Array.Copy(inputData, 155, sel, 20, 103);

            double p = Predict(sel,
                Fall_ModelWeights.ScalerMean, Fall_ModelWeights.ScalerScale,
                Fall_ModelWeights.W0, Fall_ModelWeights.B0,
                Fall_ModelWeights.W1, Fall_ModelWeights.B1,
                Fall_ModelWeights.W2, Fall_ModelWeights.B2);
            ai_message_box.Text = $"fall Inference result: [{1 - p},{p}]";

            for (int i = 0; i < Math.Min(257, inputData.Length); i++)
                FFT_buffer[257 + i] = (float)inputData[i];
            open_size = 1024; FFT_recieved_size = 1024;
            Update_FftPlot();
        }

        public static double Relu(double x) => x > 0 ? x : 0;
        public static double Sigmoid(double x) => 1.0 / (1.0 + Math.Exp(-x));

        public static double Predict(
            double[] input,
            double[] mean, double[] scale,
            double[,] W0, double[] b0,
            double[,] W1, double[] b1,
            double[,] W2, double[] b2)
        {
            int n0 = W0.GetLength(0), n1 = W0.GetLength(1), n2 = W1.GetLength(1);
            double[] x = new double[n0];
            double[] h1 = new double[n1];
            double[] h2 = new double[n2];

            for (int i = 0; i < n0; i++) x[i] = (input[i] - mean[i]) / scale[i];

            for (int j = 0; j < n1; j++)
            {
                double s = b0[j];
                for (int i = 0; i < n0; i++) s += x[i] * W0[i, j];
                h1[j] = Relu(s);
            }
            for (int j = 0; j < n2; j++)
            {
                double s = b1[j];
                for (int i = 0; i < n1; i++) s += h1[i] * W1[i, j];
                h2[j] = Relu(s);
            }
            double out_ = b2[0];
            for (int i = 0; i < n2; i++) out_ += h2[i] * W2[i, 0];
            return Sigmoid(out_);
        }

        public static double[] LocalFeatureContribution(
            double[] input,
            double[] mean, double[] scale,
            double[,] W1, double[] b1,
            double[,] W2, double[] b2,
            double[,] W3, double[] b3)
        {
            int ni = input.Length, nh = b1.Length, no = b2.Length;
            double[] hr = new double[nh], h = new double[nh];
            double[] or_ = new double[no];

            for (int j = 0; j < nh; j++)
            {
                hr[j] = b1[j];
                for (int i = 0; i < ni; i++) hr[j] += input[i] * W1[i, j];
                h[j] = Math.Tanh(hr[j]);
            }
            for (int k = 0; k < no; k++)
            {
                or_[k] = b2[k];
                for (int j = 0; j < nh; j++) or_[k] += h[j] * W2[j, k];
                or_[k] = Sigmoid(or_[k]);
            }

            double[] contrib = new double[ni];
            for (int i = 0; i < ni; i++)
            {
                double sum = 0;
                for (int j = 0; j < nh; j++) sum += W1[i, j] * W2[j, 0] * h[j];
                contrib[i] = input[i] * sum;
            }
            return contrib;
        }

        public void inference_from_serial()
        {
            bool got_bt04 = !(FFT_buffer[258] == 0 && FFT_buffer[259] == 0 && FFT_buffer[300] == 0);

            double[] bio_input = new double[258];
            Array.Copy(FFT_buffer, bio_input, 258);

            double[,] prob = new double[2, 2];
            prob[0, 0] = Predict(bio_input,
                Bio_ModelWeights.ScalerMean, Bio_ModelWeights.ScalerScale,
                Bio_ModelWeights.W0, Bio_ModelWeights.B0,
                Bio_ModelWeights.W1, Bio_ModelWeights.B1,
                Bio_ModelWeights.W2, Bio_ModelWeights.B2);
            prob[0, 1] = 1.0 - prob[0, 0];

            if (!explainview.IsDisposed)
                explainview.set_bio_local_explain(
                    LocalFeatureContribution(bio_input,
                        Bio_ModelWeights.ScalerMean, Bio_ModelWeights.ScalerScale,
                        Bio_ModelWeights.W0, Bio_ModelWeights.B0,
                        Bio_ModelWeights.W1, Bio_ModelWeights.B1,
                        Bio_ModelWeights.W2, Bio_ModelWeights.B2));

            if (!got_bt04)
            {
                SetaiMessage($"Bio result: [{prob[0, 1]:F5},{prob[0, 0]:F5}] , []");
                explainview.valid_local_fall = 0;
                return;
            }

            double[] fall_input = new double[123];
            Array.Copy(FFT_buffer, 258, fall_input, 0, 20);
            Array.Copy(FFT_buffer, 258 + 155, fall_input, 20, 103);

            prob[1, 0] = Predict(fall_input,
                Fall_ModelWeights.ScalerMean, Fall_ModelWeights.ScalerScale,
                Fall_ModelWeights.W0, Fall_ModelWeights.B0,
                Fall_ModelWeights.W1, Fall_ModelWeights.B1,
                Fall_ModelWeights.W2, Fall_ModelWeights.B2);
            prob[1, 1] = 1.0 - prob[1, 0];

            if (!explainview.IsDisposed)
                explainview.set_fall_local_explain(
                    LocalFeatureContribution(fall_input,
                        Fall_ModelWeights.ScalerMean, Fall_ModelWeights.ScalerScale,
                        Fall_ModelWeights.W0, Fall_ModelWeights.B0,
                        Fall_ModelWeights.W1, Fall_ModelWeights.B1,
                        Fall_ModelWeights.W2, Fall_ModelWeights.B2));

            SetaiMessage($"Bio result: [{prob[0, 1]:F5},{prob[0, 0]:F5}] , " +
                         $"Fall result: [{prob[1, 1]:F5},{prob[1, 0]:F5}]");
        }

        // ── Misc ──────────────────────────────────────────────────────────────
        private void aIExplainableViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (explainview.IsDisposed) explainview = new aiexplainview();
            explainview.Show();
        }

        private void askBeforeSaveToolStripMenuItem_Click(object sender, EventArgs e)
            => askBeforeSaveToolStripMenuItem.Checked = !askBeforeSaveToolStripMenuItem.Checked;

        private void exportBT01BT02ToolStripMenuItem_Click(object sender, EventArgs e)
            => exportBT01BT02ToolStripMenuItem.Checked = !exportBT01BT02ToolStripMenuItem.Checked;

        private void exportBT03BT04ToolStripMenuItem_Click(object sender, EventArgs e)
            => exportBT03BT04ToolStripMenuItem.Checked = !exportBT03BT04ToolStripMenuItem.Checked;

        private void button2_Click_3(object sender, EventArgs e)
        {
            auto_explain_data_enable = !auto_explain_data_enable;
            auto_explain_but.BackColor = auto_explain_data_enable
                ? System.Drawing.Color.LightGreen : SystemColors.Control;
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
            => MessageBox.Show("Serial FFT Plotter v1.1\nCreated by Somsin Tongkrairat",
                "About Serial FFT Plotter", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void toolStripMenuItem1_Click(object sender, EventArgs e) { }

        private void fFTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            use_FrFT = false;
            frFTToolStripMenuItem.Checked = false;
            fFTToolStripMenuItem.Checked = true;
            groupBox3.Text = "FFT"; button7.Text = "FFT";
        }

        private void frFTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            use_FrFT = true;
            frFTToolStripMenuItem.Checked = true;
            fFTToolStripMenuItem.Checked = false;
            groupBox3.Text = "FrFT"; button7.Text = "FrFT";
        }

        private void formsPlot_stream_Load(object sender, EventArgs e) { }
        private void formsPlot_capture_Load(object sender, EventArgs e) { }
        private void formsPlot_fft_Load(object sender, EventArgs e) { }

        // ── Dynamic layout ────────────────────────────────────────────────────
        private void Form_SizeChanged(object sender, EventArgs e) { LayoutGraphs(); }

        private void LayoutGraphs()
        {
            const int margin = 6;
            const int settingH = 120;
            const int statusH = 22;
            const int menuH = 24;
            const int groupGap = 4;
            const int groupTitleH = 18;   // GroupBox title bar height

            int formW = this.ClientSize.Width;
            int formH = this.ClientSize.Height;

            int totalAvail = formH - menuH - statusH - settingH - margin * 4 - groupGap * 2;
            int graphH = Math.Max(60, totalAvail / 3);
            int graphW = formW - margin * 2;
            int x = margin;

            int y1 = menuH + margin;
            int y2 = y1 + graphH + groupGap;
            int y3 = y2 + graphH + groupGap;
            int ySet = formH - statusH - settingH - margin;
            int h3 = ySet - y3;

            // ปรับขนาด groupBox
            groupBox2.SetBounds(x, y1, graphW, graphH);
            groupBox1.SetBounds(x, y2, graphW, graphH);
            groupBox3.SetBounds(x, y3, graphW, h3);
            groupBox4.SetBounds(x, ySet, graphW, settingH);

            // ปรับขนาด formsPlot ให้เต็ม groupBox ของตัวเอง
            // padding: left=4, right=4, top=groupTitleH, bottom=4
            const int pad = 4;
            int pw = graphW - pad * 2;

            // Streaming plot เต็ม groupBox2
            formsPlot_stream.SetBounds(pad, groupTitleH,
                pw, graphH - groupTitleH - pad);

            // Captured Signal: formsPlot เต็ม groupBox1 เหมือน stream
            // ปุ่ม Back/Next/WindowPage ตำแหน่งตาม Designer ไม่แตะ
            formsPlot_capture.SetBounds(pad, groupTitleH,
                pw, graphH - groupTitleH - pad);

            // FFT plot เต็ม groupBox3
            formsPlot_fft.SetBounds(pad, groupTitleH,
                pw, h3 - groupTitleH - pad);
        }

        private void Next_Click(object sender, EventArgs e)
        {
            if (captureCount == 0) return;
            // ไปดู window ที่ใหม่กว่า (index สูงขึ้น)
            if (captureViewIdx < captureCount - 1)
            {
                captureViewIdx++;
                captureUserZoomed = false;
                ShowCaptureWindow(captureViewIdx);
                UpdateWindowPageLabel();
            }
        }

        private void Back_Click(object sender, EventArgs e)
        {
            if (captureCount == 0) return;
            // ไปดู window ที่เก่ากว่า (index ลดลง)
            if (captureViewIdx > 0)
            {
                captureViewIdx--;
                captureUserZoomed = false;
                ShowCaptureWindow(captureViewIdx);
                UpdateWindowPageLabel();
            }
        }

        private void WindowPage_Click(object sender, EventArgs e) { }

        private void RefreshDataButt_Click(object sender, EventArgs e)
        {
            // ── Reset ทุก state กลับเป็นค่าเริ่มต้น เหมือนเพิ่งเปิดโปรแกรม ──────────

            // 1. Serial state machine
            serial_state = 0;
            receive_data_size = 0;
            receive_data_counter = 0;
            serial_buffer_data = 0;

            // 2. Stream buffer
            Array.Clear(stream_buffer, 0, stream_buffer.Length);
            stream_buffer_idx = 0;

            // 3. Circular stream buffer + Y tracker
            Array.Clear(streamCircBuf, 0, streamCircBuf.Length);
            streamWriteIdx = 0;
            streamFillCount = 0;
            streamYMin = float.MaxValue;
            streamYMax = float.MinValue;
            streamUserZoomed = false;

            // 4. Capture buffer
            Array.Clear(capture_buffer, 0, capture_buffer.Length);
            capture_recieved_size = 0;
            capture_line_idx = -1;
            capture_line2_idx = -1;

            // 5. Capture history ring buffer
            for (int i = 0; i < MAX_CAPTURE_WINDOWS; i++)
            {
                captureHistory[i] = null;
                captureHistorySize[i] = 0;
            }
            captureWriteHead = 0;
            captureCount = 0;
            captureViewIdx = -1;
            captureUserZoomed = false;
            WindowPage.Text = "0/" + MAX_CAPTURE_WINDOWS;

            // 6. FFT buffer
            Array.Clear(FFT_buffer, 0, FFT_buffer.Length);
            FFT_recieved_size = 0;
            fftUserZoomed = false;
            get_new_fft_frame = false;

            // 7. Record data
            record_data.Clear();

            // 8. Serial queue — drain ทิ้งทั้งหมด
            while (_serialQueue.TryDequeue(out _)) { }

            // 9. Re-init plots
            Setup_StreamPlot();
            Setup_FftPlot();

            formsPlot_capture.Plot.Clear();
            formsPlot_capture.Refresh();
        }
    }
}