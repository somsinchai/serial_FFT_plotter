namespace serial_FFT_plotter
{
    partial class BlueOakPlotterForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.formsPlot_stream = new ScottPlot.FormsPlot();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.WindowPage = new System.Windows.Forms.Label();
            this.Next = new System.Windows.Forms.Button();
            this.Back = new System.Windows.Forms.Button();
            this.formsPlot_capture = new ScottPlot.FormsPlot();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.formsPlot_fft = new ScottPlot.FormsPlot();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.auto_explain_but = new System.Windows.Forms.Button();
            this.auto_export_but = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.serial_port_baud_box = new System.Windows.Forms.ComboBox();
            this.sampling_selected_max_text = new System.Windows.Forms.Label();
            this.track_bar_num = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.button7 = new System.Windows.Forms.Button();
            this.trackBar1 = new System.Windows.Forms.TrackBar();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.streamming_max_box = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.serial_port_name_box = new System.Windows.Forms.ComboBox();
            this.serialPort = new System.IO.Ports.SerialPort(this.components);
            this.stream_draw_timer = new System.Windows.Forms.Timer(this.components);
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.saveFileDialog2 = new System.Windows.Forms.SaveFileDialog();
            this.saveFileDialog3 = new System.Windows.Forms.SaveFileDialog();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.device_message_box = new System.Windows.Forms.ToolStripStatusLabel();
            this.system_message_box = new System.Windows.Forms.ToolStripStatusLabel();
            this.ai_message_box = new System.Windows.Forms.ToolStripStatusLabel();
            this.auto_export_save_dialog = new System.Windows.Forms.SaveFileDialog();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openDataFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openFFTFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveFFTFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cropDataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataSizeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fFTLogScaleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.markIndex129BT01BT02ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.markIndex257BT030BT04ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.switchFFTStylebarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.FTOptionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fFTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.frFTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aIOptionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inferenceUsingBTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inferenceUsingBTFallToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aIExplainableViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportOptionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportBT01BT02ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportBT03BT04ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.askBeforeSaveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.joblib_opener = new System.Windows.Forms.OpenFileDialog();
            this.csv_opener = new System.Windows.Forms.OpenFileDialog();
            this.RefreshDataButt = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.track_bar_num)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.streamming_max_box)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.formsPlot_stream);
            this.groupBox2.Location = new System.Drawing.Point(6, 27);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1084, 190);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Streaming Signal";
            // 
            // formsPlot_stream
            // 
            this.formsPlot_stream.Location = new System.Drawing.Point(1, 15);
            this.formsPlot_stream.Margin = new System.Windows.Forms.Padding(0);
            this.formsPlot_stream.Name = "formsPlot_stream";
            this.formsPlot_stream.Size = new System.Drawing.Size(1082, 170);
            this.formsPlot_stream.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.WindowPage);
            this.groupBox1.Controls.Add(this.Next);
            this.groupBox1.Controls.Add(this.Back);
            this.groupBox1.Controls.Add(this.formsPlot_capture);
            this.groupBox1.Location = new System.Drawing.Point(6, 223);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1084, 190);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Captured Signal";
            // 
            // WindowPage
            // 
            this.WindowPage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.WindowPage.AutoSize = true;
            this.WindowPage.Location = new System.Drawing.Point(1000, 170);
            this.WindowPage.Name = "WindowPage";
            this.WindowPage.Size = new System.Drawing.Size(24, 13);
            this.WindowPage.TabIndex = 8;
            this.WindowPage.Text = "0/5";
            this.WindowPage.Click += new System.EventHandler(this.WindowPage_Click);
            // 
            // Next
            // 
            this.Next.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.Next.Location = new System.Drawing.Point(1029, 165);
            this.Next.Name = "Next";
            this.Next.Size = new System.Drawing.Size(55, 23);
            this.Next.TabIndex = 6;
            this.Next.Text = "Next ->";
            this.Next.UseVisualStyleBackColor = true;
            this.Next.Click += new System.EventHandler(this.Next_Click);
            // 
            // Back
            // 
            this.Back.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.Back.Location = new System.Drawing.Point(0, 165);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(55, 23);
            this.Back.TabIndex = 7;
            this.Back.Text = "<- Back";
            this.Back.UseVisualStyleBackColor = true;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // formsPlot_capture
            // 
            this.formsPlot_capture.Location = new System.Drawing.Point(1, 15);
            this.formsPlot_capture.Margin = new System.Windows.Forms.Padding(0);
            this.formsPlot_capture.Name = "formsPlot_capture";
            this.formsPlot_capture.Size = new System.Drawing.Size(1082, 170);
            this.formsPlot_capture.TabIndex = 9;
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.formsPlot_fft);
            this.groupBox3.Location = new System.Drawing.Point(6, 419);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1084, 190);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "FFT";
            // 
            // formsPlot_fft
            // 
            this.formsPlot_fft.Location = new System.Drawing.Point(1, 15);
            this.formsPlot_fft.Margin = new System.Windows.Forms.Padding(0);
            this.formsPlot_fft.Name = "formsPlot_fft";
            this.formsPlot_fft.Size = new System.Drawing.Size(1082, 170);
            this.formsPlot_fft.TabIndex = 0;
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox4.Controls.Add(this.RefreshDataButt);
            this.groupBox4.Controls.Add(this.auto_explain_but);
            this.groupBox4.Controls.Add(this.auto_export_but);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.serial_port_baud_box);
            this.groupBox4.Controls.Add(this.sampling_selected_max_text);
            this.groupBox4.Controls.Add(this.track_bar_num);
            this.groupBox4.Controls.Add(this.label3);
            this.groupBox4.Controls.Add(this.button7);
            this.groupBox4.Controls.Add(this.trackBar1);
            this.groupBox4.Controls.Add(this.button5);
            this.groupBox4.Controls.Add(this.button4);
            this.groupBox4.Controls.Add(this.button3);
            this.groupBox4.Controls.Add(this.streamming_max_box);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.button1);
            this.groupBox4.Controls.Add(this.label1);
            this.groupBox4.Controls.Add(this.serial_port_name_box);
            this.groupBox4.Location = new System.Drawing.Point(6, 615);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(1084, 116);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Setting";
            // 
            // auto_explain_but
            // 
            this.auto_explain_but.Location = new System.Drawing.Point(514, 21);
            this.auto_explain_but.Name = "auto_explain_but";
            this.auto_explain_but.Size = new System.Drawing.Size(82, 87);
            this.auto_explain_but.TabIndex = 26;
            this.auto_explain_but.TabStop = false;
            this.auto_explain_but.Text = "Auto explain\ncapture data";
            this.auto_explain_but.UseVisualStyleBackColor = true;
            this.auto_explain_but.Click += new System.EventHandler(this.button2_Click_3);
            // 
            // auto_export_but
            // 
            this.auto_export_but.Location = new System.Drawing.Point(426, 21);
            this.auto_export_but.Name = "auto_export_but";
            this.auto_export_but.Size = new System.Drawing.Size(82, 87);
            this.auto_export_but.TabIndex = 25;
            this.auto_export_but.Text = "Auto export\ncapture data";
            this.auto_export_but.UseVisualStyleBackColor = true;
            this.auto_export_but.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 13);
            this.label4.TabIndex = 24;
            this.label4.Text = "BAUD :";
            // 
            // serial_port_baud_box
            // 
            this.serial_port_baud_box.FormattingEnabled = true;
            this.serial_port_baud_box.Items.AddRange(new object[] {
            "9600",
            "57600",
            "115200",
            "460800",
            "921600",
            "1000000"});
            this.serial_port_baud_box.Location = new System.Drawing.Point(92, 21);
            this.serial_port_baud_box.Name = "serial_port_baud_box";
            this.serial_port_baud_box.Size = new System.Drawing.Size(85, 21);
            this.serial_port_baud_box.TabIndex = 23;
            // 
            // sampling_selected_max_text
            // 
            this.sampling_selected_max_text.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sampling_selected_max_text.AutoSize = true;
            this.sampling_selected_max_text.Location = new System.Drawing.Point(882, 60);
            this.sampling_selected_max_text.Name = "sampling_selected_max_text";
            this.sampling_selected_max_text.Size = new System.Drawing.Size(38, 13);
            this.sampling_selected_max_text.TabIndex = 22;
            this.sampling_selected_max_text.Text = "max(0)";
            // 
            // track_bar_num
            // 
            this.track_bar_num.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.track_bar_num.Enabled = false;
            this.track_bar_num.Location = new System.Drawing.Point(716, 57);
            this.track_bar_num.Name = "track_bar_num";
            this.track_bar_num.Size = new System.Drawing.Size(156, 20);
            this.track_bar_num.TabIndex = 21;
            this.track_bar_num.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.track_bar_num.ValueChanged += new System.EventHandler(this.track_bar_num_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(604, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Range :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // button7
            // 
            this.button7.Enabled = false;
            this.button7.Location = new System.Drawing.Point(371, 20);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(49, 88);
            this.button7.TabIndex = 12;
            this.button7.Text = "FFT";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // trackBar1
            // 
            this.trackBar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.trackBar1.Enabled = false;
            this.trackBar1.Location = new System.Drawing.Point(649, 19);
            this.trackBar1.Maximum = 10000;
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(328, 45);
            this.trackBar1.TabIndex = 11;
            this.trackBar1.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // button5
            // 
            this.button5.Enabled = false;
            this.button5.Location = new System.Drawing.Point(309, 69);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(56, 41);
            this.button5.TabIndex = 9;
            this.button5.Text = "Stop Record";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(309, 19);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(56, 41);
            this.button4.TabIndex = 8;
            this.button4.Text = "Record";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(183, 21);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(52, 89);
            this.button3.TabIndex = 7;
            this.button3.Text = "Refresh port";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // streamming_max_box
            // 
            this.streamming_max_box.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.streamming_max_box.DecimalPlaces = 1;
            this.streamming_max_box.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.streamming_max_box.Location = new System.Drawing.Point(986, 19);
            this.streamming_max_box.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.streamming_max_box.Name = "streamming_max_box";
            this.streamming_max_box.Size = new System.Drawing.Size(80, 20);
            this.streamming_max_box.TabIndex = 6;
            this.streamming_max_box.Value = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.streamming_max_box.ValueChanged += new System.EventHandler(this.streamming_max_box_ValueChanged);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(983, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "streamming Max";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(22, 87);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(155, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Connect";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "COM PORT:";
            // 
            // serial_port_name_box
            // 
            this.serial_port_name_box.FormattingEnabled = true;
            this.serial_port_name_box.Location = new System.Drawing.Point(92, 53);
            this.serial_port_name_box.Name = "serial_port_name_box";
            this.serial_port_name_box.Size = new System.Drawing.Size(85, 21);
            this.serial_port_name_box.TabIndex = 0;
            // 
            // serialPort
            // 
            this.serialPort.BaudRate = 460800;
            this.serialPort.PortName = "COM9";
            this.serialPort.DataReceived += new System.IO.Ports.SerialDataReceivedEventHandler(this.serialPort_DataReceived);
            // 
            // stream_draw_timer
            // 
            this.stream_draw_timer.Interval = 50;
            this.stream_draw_timer.Tick += new System.EventHandler(this.stream_draw_timer_Tick);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            this.openFileDialog1.Filter = "Blue OAK file|*.pong;*.mang;*.tie|All files (*.*)|*.*";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.DefaultExt = "pong";
            this.saveFileDialog1.FileName = "datapoint";
            this.saveFileDialog1.Filter = "Pong file|*.pong";
            this.saveFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(this.saveFileDialog1_FileOk);
            // 
            // saveFileDialog2
            // 
            this.saveFileDialog2.DefaultExt = "mang";
            this.saveFileDialog2.FileName = "datacrop";
            this.saveFileDialog2.Filter = "Mang file|*.mang";
            // 
            // saveFileDialog3
            // 
            this.saveFileDialog3.DefaultExt = "tie";
            this.saveFileDialog3.FileName = "fftpoint";
            this.saveFileDialog3.Filter = "Tie file|*.tie";
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.device_message_box,
            this.system_message_box,
            this.ai_message_box});
            this.statusStrip1.Location = new System.Drawing.Point(0, 738);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1096, 22);
            this.statusStrip1.TabIndex = 4;
            // 
            // device_message_box
            // 
            this.device_message_box.Name = "device_message_box";
            this.device_message_box.Size = new System.Drawing.Size(70, 17);
            this.device_message_box.Text = "no message";
            this.device_message_box.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // system_message_box
            // 
            this.system_message_box.Margin = new System.Windows.Forms.Padding(100, 3, 0, 2);
            this.system_message_box.Name = "system_message_box";
            this.system_message_box.Size = new System.Drawing.Size(39, 17);
            this.system_message_box.Text = "Ready";
            // 
            // ai_message_box
            // 
            this.ai_message_box.Margin = new System.Windows.Forms.Padding(50, 3, 300, 2);
            this.ai_message_box.Name = "ai_message_box";
            this.ai_message_box.Size = new System.Drawing.Size(52, 17);
            this.ai_message_box.Text = "AI status";
            // 
            // auto_export_save_dialog
            // 
            this.auto_export_save_dialog.DefaultExt = "csv";
            this.auto_export_save_dialog.FileName = "auto_export";
            this.auto_export_save_dialog.Filter = "CSV file|*.csv";
            this.auto_export_save_dialog.Title = "Auto export save file";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.dataToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.FTOptionToolStripMenuItem,
            this.aIOptionToolStripMenuItem,
            this.exportOptionToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1096, 24);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openDataFileToolStripMenuItem,
            this.openFFTFileToolStripMenuItem,
            this.saveFFTFileToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // openDataFileToolStripMenuItem
            // 
            this.openDataFileToolStripMenuItem.Name = "openDataFileToolStripMenuItem";
            this.openDataFileToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
            this.openDataFileToolStripMenuItem.Text = "Open Data File";
            this.openDataFileToolStripMenuItem.Click += new System.EventHandler(this.openDataFileToolStripMenuItem_Click);
            // 
            // openFFTFileToolStripMenuItem
            // 
            this.openFFTFileToolStripMenuItem.Name = "openFFTFileToolStripMenuItem";
            this.openFFTFileToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
            this.openFFTFileToolStripMenuItem.Text = "Open FFT File";
            this.openFFTFileToolStripMenuItem.Click += new System.EventHandler(this.openFFTFileToolStripMenuItem_Click);
            // 
            // saveFFTFileToolStripMenuItem
            // 
            this.saveFFTFileToolStripMenuItem.Name = "saveFFTFileToolStripMenuItem";
            this.saveFFTFileToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
            this.saveFFTFileToolStripMenuItem.Text = "Save FFT File";
            this.saveFFTFileToolStripMenuItem.Click += new System.EventHandler(this.saveFFTFileToolStripMenuItem_Click);
            // 
            // dataToolStripMenuItem
            // 
            this.dataToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cropDataToolStripMenuItem,
            this.dataSizeToolStripMenuItem});
            this.dataToolStripMenuItem.Name = "dataToolStripMenuItem";
            this.dataToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
            this.dataToolStripMenuItem.Text = "&Data";
            // 
            // cropDataToolStripMenuItem
            // 
            this.cropDataToolStripMenuItem.Name = "cropDataToolStripMenuItem";
            this.cropDataToolStripMenuItem.Size = new System.Drawing.Size(127, 22);
            this.cropDataToolStripMenuItem.Text = "Crop Data";
            this.cropDataToolStripMenuItem.Click += new System.EventHandler(this.cropDataToolStripMenuItem_Click);
            // 
            // dataSizeToolStripMenuItem
            // 
            this.dataSizeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2,
            this.toolStripMenuItem3,
            this.toolStripMenuItem4,
            this.toolStripMenuItem5});
            this.dataSizeToolStripMenuItem.Name = "dataSizeToolStripMenuItem";
            this.dataSizeToolStripMenuItem.Size = new System.Drawing.Size(127, 22);
            this.dataSizeToolStripMenuItem.Text = "Data size";
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Checked = true;
            this.toolStripMenuItem2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(98, 22);
            this.toolStripMenuItem2.Text = "1024";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(98, 22);
            this.toolStripMenuItem3.Text = "512";
            this.toolStripMenuItem3.Click += new System.EventHandler(this.toolStripMenuItem3_Click);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(98, 22);
            this.toolStripMenuItem4.Text = "256";
            this.toolStripMenuItem4.Click += new System.EventHandler(this.toolStripMenuItem4_Click);
            // 
            // toolStripMenuItem5
            // 
            this.toolStripMenuItem5.Name = "toolStripMenuItem5";
            this.toolStripMenuItem5.Size = new System.Drawing.Size(98, 22);
            this.toolStripMenuItem5.Text = "128";
            this.toolStripMenuItem5.Click += new System.EventHandler(this.toolStripMenuItem5_Click);
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fFTLogScaleToolStripMenuItem,
            this.markIndex129BT01BT02ToolStripMenuItem,
            this.markIndex257BT030BT04ToolStripMenuItem,
            this.switchFFTStylebarToolStripMenuItem});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.viewToolStripMenuItem.Text = "&View";
            // 
            // fFTLogScaleToolStripMenuItem
            // 
            this.fFTLogScaleToolStripMenuItem.Name = "fFTLogScaleToolStripMenuItem";
            this.fFTLogScaleToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.fFTLogScaleToolStripMenuItem.Text = "FFT log scale";
            this.fFTLogScaleToolStripMenuItem.Click += new System.EventHandler(this.fFTLogScaleToolStripMenuItem_Click);
            // 
            // markIndex129BT01BT02ToolStripMenuItem
            // 
            this.markIndex129BT01BT02ToolStripMenuItem.Name = "markIndex129BT01BT02ToolStripMenuItem";
            this.markIndex129BT01BT02ToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.markIndex129BT01BT02ToolStripMenuItem.Text = "Mark index 129 (BT01 & BT02)";
            this.markIndex129BT01BT02ToolStripMenuItem.Click += new System.EventHandler(this.markIndex129BT01BT02ToolStripMenuItem_Click);
            // 
            // markIndex257BT030BT04ToolStripMenuItem
            // 
            this.markIndex257BT030BT04ToolStripMenuItem.Name = "markIndex257BT030BT04ToolStripMenuItem";
            this.markIndex257BT030BT04ToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.markIndex257BT030BT04ToolStripMenuItem.Text = "Mark index 257 (BT03 & BT04)";
            this.markIndex257BT030BT04ToolStripMenuItem.Click += new System.EventHandler(this.markIndex257BT030BT04ToolStripMenuItem_Click);
            // 
            // switchFFTStylebarToolStripMenuItem
            // 
            this.switchFFTStylebarToolStripMenuItem.Name = "switchFFTStylebarToolStripMenuItem";
            this.switchFFTStylebarToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.switchFFTStylebarToolStripMenuItem.Text = "switch FFT style (bar)";
            this.switchFFTStylebarToolStripMenuItem.Click += new System.EventHandler(this.switchFFTStylebarToolStripMenuItem_Click);
            // 
            // FTOptionToolStripMenuItem
            // 
            this.FTOptionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fFTToolStripMenuItem,
            this.frFTToolStripMenuItem});
            this.FTOptionToolStripMenuItem.Name = "FTOptionToolStripMenuItem";
            this.FTOptionToolStripMenuItem.Size = new System.Drawing.Size(70, 20);
            this.FTOptionToolStripMenuItem.Text = "FT option";
            this.FTOptionToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // fFTToolStripMenuItem
            // 
            this.fFTToolStripMenuItem.CheckOnClick = true;
            this.fFTToolStripMenuItem.Name = "fFTToolStripMenuItem";
            this.fFTToolStripMenuItem.Size = new System.Drawing.Size(97, 22);
            this.fFTToolStripMenuItem.Text = "FFT";
            this.fFTToolStripMenuItem.Click += new System.EventHandler(this.fFTToolStripMenuItem_Click);
            // 
            // frFTToolStripMenuItem
            // 
            this.frFTToolStripMenuItem.Checked = true;
            this.frFTToolStripMenuItem.CheckOnClick = true;
            this.frFTToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.frFTToolStripMenuItem.Name = "frFTToolStripMenuItem";
            this.frFTToolStripMenuItem.Size = new System.Drawing.Size(97, 22);
            this.frFTToolStripMenuItem.Text = "FrFT";
            this.frFTToolStripMenuItem.Click += new System.EventHandler(this.frFTToolStripMenuItem_Click);
            // 
            // aIOptionToolStripMenuItem
            // 
            this.aIOptionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.inferenceUsingBTToolStripMenuItem,
            this.inferenceUsingBTFallToolStripMenuItem,
            this.aIExplainableViewToolStripMenuItem});
            this.aIOptionToolStripMenuItem.Name = "aIOptionToolStripMenuItem";
            this.aIOptionToolStripMenuItem.Size = new System.Drawing.Size(68, 20);
            this.aIOptionToolStripMenuItem.Text = "AI option";
            // 
            // inferenceUsingBTToolStripMenuItem
            // 
            this.inferenceUsingBTToolStripMenuItem.Name = "inferenceUsingBTToolStripMenuItem";
            this.inferenceUsingBTToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.inferenceUsingBTToolStripMenuItem.Text = "inference using BT (Bio)";
            this.inferenceUsingBTToolStripMenuItem.Click += new System.EventHandler(this.inferenceUsingBTToolStripMenuItem_Click);
            // 
            // inferenceUsingBTFallToolStripMenuItem
            // 
            this.inferenceUsingBTFallToolStripMenuItem.Name = "inferenceUsingBTFallToolStripMenuItem";
            this.inferenceUsingBTFallToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.inferenceUsingBTFallToolStripMenuItem.Text = "inference using BT (Fall)";
            this.inferenceUsingBTFallToolStripMenuItem.Click += new System.EventHandler(this.inferenceUsingBTFallToolStripMenuItem_Click);
            // 
            // aIExplainableViewToolStripMenuItem
            // 
            this.aIExplainableViewToolStripMenuItem.Name = "aIExplainableViewToolStripMenuItem";
            this.aIExplainableViewToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.aIExplainableViewToolStripMenuItem.Text = "AI explainable view";
            this.aIExplainableViewToolStripMenuItem.Click += new System.EventHandler(this.aIExplainableViewToolStripMenuItem_Click);
            // 
            // exportOptionToolStripMenuItem
            // 
            this.exportOptionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exportBT01BT02ToolStripMenuItem,
            this.exportBT03BT04ToolStripMenuItem,
            this.askBeforeSaveToolStripMenuItem});
            this.exportOptionToolStripMenuItem.Name = "exportOptionToolStripMenuItem";
            this.exportOptionToolStripMenuItem.Size = new System.Drawing.Size(90, 20);
            this.exportOptionToolStripMenuItem.Text = "Export option";
            // 
            // exportBT01BT02ToolStripMenuItem
            // 
            this.exportBT01BT02ToolStripMenuItem.Name = "exportBT01BT02ToolStripMenuItem";
            this.exportBT01BT02ToolStripMenuItem.Size = new System.Drawing.Size(163, 22);
            this.exportBT01BT02ToolStripMenuItem.Text = "Export BT01 BT02";
            this.exportBT01BT02ToolStripMenuItem.Click += new System.EventHandler(this.exportBT01BT02ToolStripMenuItem_Click);
            // 
            // exportBT03BT04ToolStripMenuItem
            // 
            this.exportBT03BT04ToolStripMenuItem.Name = "exportBT03BT04ToolStripMenuItem";
            this.exportBT03BT04ToolStripMenuItem.Size = new System.Drawing.Size(163, 22);
            this.exportBT03BT04ToolStripMenuItem.Text = "Export BT03 BT04";
            this.exportBT03BT04ToolStripMenuItem.Click += new System.EventHandler(this.exportBT03BT04ToolStripMenuItem_Click);
            // 
            // askBeforeSaveToolStripMenuItem
            // 
            this.askBeforeSaveToolStripMenuItem.Name = "askBeforeSaveToolStripMenuItem";
            this.askBeforeSaveToolStripMenuItem.Size = new System.Drawing.Size(163, 22);
            this.askBeforeSaveToolStripMenuItem.Text = "Ask before save";
            this.askBeforeSaveToolStripMenuItem.Click += new System.EventHandler(this.askBeforeSaveToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "&Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(107, 22);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // joblib_opener
            // 
            this.joblib_opener.FileName = "model_file";
            this.joblib_opener.Filter = "Model file|*.onnx;|All files (*.*)|*.*";
            // 
            // csv_opener
            // 
            this.csv_opener.FileName = "BT_file";
            this.csv_opener.Filter = "CSV file|*.csv;|All files (*.*)|*.*";
            // 
            // RefreshDataButt
            // 
            this.RefreshDataButt.Location = new System.Drawing.Point(241, 21);
            this.RefreshDataButt.Name = "RefreshDataButt";
            this.RefreshDataButt.Size = new System.Drawing.Size(52, 89);
            this.RefreshDataButt.TabIndex = 27;
            this.RefreshDataButt.Text = "Reset data";
            this.RefreshDataButt.UseVisualStyleBackColor = true;
            this.RefreshDataButt.Click += new System.EventHandler(this.RefreshDataButt_Click);
            // 
            // BlueOakPlotterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1096, 760);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "BlueOakPlotterForm";
            this.Text = "Serial FFT/FrFT Plotter";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.SizeChanged += new System.EventHandler(this.Form_SizeChanged);
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.track_bar_num)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.streamming_max_box)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private ScottPlot.FormsPlot formsPlot_stream;
        private ScottPlot.FormsPlot formsPlot_capture;
        private ScottPlot.FormsPlot formsPlot_fft;
        private System.Windows.Forms.NumericUpDown streamming_max_box;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox serial_port_name_box;
        private System.Windows.Forms.Button button3;
        private System.IO.Ports.SerialPort serialPort;
        private System.Windows.Forms.Timer stream_draw_timer;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.TrackBar trackBar1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.SaveFileDialog saveFileDialog2;
        private System.Windows.Forms.SaveFileDialog saveFileDialog3;
        private System.Windows.Forms.NumericUpDown track_bar_num;
        private System.Windows.Forms.Label sampling_selected_max_text;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox serial_port_baud_box;
        private System.Windows.Forms.Button auto_export_but;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.SaveFileDialog auto_export_save_dialog;
        private System.Windows.Forms.ToolStripStatusLabel device_message_box;
        private System.Windows.Forms.ToolStripStatusLabel system_message_box;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openDataFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openFFTFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cropDataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dataSizeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem saveFFTFileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fFTLogScaleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem markIndex129BT01BT02ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem markIndex257BT030BT04ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem switchFFTStylebarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem FTOptionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fFTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem frFTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aIOptionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inferenceUsingBTToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inferenceUsingBTFallToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog joblib_opener;
        private System.Windows.Forms.OpenFileDialog csv_opener;
        private System.Windows.Forms.ToolStripStatusLabel ai_message_box;
        private System.Windows.Forms.ToolStripMenuItem aIExplainableViewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportOptionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportBT01BT02ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportBT03BT04ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem askBeforeSaveToolStripMenuItem;
        private System.Windows.Forms.Button auto_explain_but;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.Button Next;
        private System.Windows.Forms.Button Back;
        private System.Windows.Forms.Label WindowPage;
        private System.Windows.Forms.Button RefreshDataButt;
    }
}