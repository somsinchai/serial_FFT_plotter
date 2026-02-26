using System;
using System.Numerics;

namespace serial_FFT_plotter
{
    /// <summary>
    /// Fractional Fourier Transform (FrFT) implementation using Chirp-z algorithm
    /// </summary>
    public static class FractionalFourierTransform
    {
        /// <summary>
        /// Compute FrFT of real input signal
        /// </summary>
        /// <param name="input">Input signal (real values)</param>
        /// <param name="alpha">Fractional order (0.0 to 2.0, where 1.0 = standard FFT)</param>
        /// <returns>FrFT magnitude spectrum</returns>
        public static float[] ComputeFrFT(float[] input, double alpha)
        {
            if (alpha < 0.01) alpha = 0.01;  // Avoid division by zero
            if (alpha > 2.0) alpha = 2.0;

            int N = input.Length;
            double angle = alpha * Math.PI / 2.0;
            
            Complex[] complexInput = new Complex[N];
            for (int i = 0; i < N; i++)
            {
                complexInput[i] = new Complex(input[i], 0);
            }

            Complex[] result = ChirpZTransform(complexInput, angle);

            float[] magnitude = new float[N];
            for (int i = 0; i < N; i++)
            {
                magnitude[i] = (float)result[i].Magnitude;
            }

            return magnitude;
        }

        /// <summary>
        /// Chirp-Z Transform for computing FrFT
        /// </summary>
        private static Complex[] ChirpZTransform(Complex[] x, double alpha)
        {
            int N = x.Length;
            Complex[] y = new Complex[N];

            // Pre-compute chirp signals
            double[] chirpReal = new double[N];
            double[] chirpImag = new double[N];
            double[] deChirpReal = new double[N];
            double[] deChirpImag = new double[N];

            double k = -Math.PI * alpha / (N * N);

            for (int n = 0; n < N; n++)
            {
                double nSquared = n * n;
                double chirpAngle = k * nSquared;

                chirpReal[n] = Math.Cos(chirpAngle);
                chirpImag[n] = Math.Sin(chirpAngle);
                deChirpReal[n] = Math.Cos(-chirpAngle);
                deChirpImag[n] = Math.Sin(-chirpAngle);
            }

            // Apply chirp pre-filter
            Complex[] chirpedInput = new Complex[N];
            for (int n = 0; n < N; n++)
            {
                Complex chirp = new Complex(chirpReal[n], chirpImag[n]);
                chirpedInput[n] = x[n] * chirp;
            }

            // Convolve with chirp kernel using FFT (circular convolution)
            Complex[] convResult = CircularConvolution(chirpedInput, chirpReal, chirpImag, N);

            // Apply de-chirp filter
            for (int m = 0; m < N; m++)
            {
                Complex deChirp = new Complex(deChirpReal[m], deChirpImag[m]);
                y[m] = convResult[m] * deChirp;
            }

            return y;
        }

        /// <summary>
        /// Circular convolution using FFT
        /// </summary>
        private static Complex[] CircularConvolution(Complex[] signal, double[] kernelReal, double[] kernelImag, int N)
        {
            // Simple direct convolution for smaller sizes to avoid complications
            Complex[] result = new Complex[N];

            for (int m = 0; m < N; m++)
            {
                Complex sum = Complex.Zero;
                for (int n = 0; n < N; n++)
                {
                    int idx = (m - n + N) % N;
                    Complex kernel = new Complex(kernelReal[idx], kernelImag[idx]);
                    sum += signal[n] * kernel;
                }
                result[m] = sum;
            }

            return result;
        }

        /// <summary>
        /// Get optimal alpha value for fall detection
        /// </summary>
        public static double GetOptimalAlpha()
        {
            return 1.5;  // Default for fall detection
        }
    }
}
