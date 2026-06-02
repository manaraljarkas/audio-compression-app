using System;
using System.IO;

namespace audio_compression_app
{
    /// <summary>
    /// Provides static methods for compressing and decompressing 16-bit PCM audio
    /// using Delta Modulation, μ-law (nonlinear quantization), and DPCM.
    /// Delta and DPCM are channel-aware: they predict per channel so interleaved
    /// stereo data is handled correctly.
    /// </summary>
    public static class AudioCompressor
    {
        // ---------------------------------------------------------------------
        // WAV I/O
        // ---------------------------------------------------------------------

        /// <summary>
        /// Read 16-bit PCM samples from a WAV file. Assumes little-endian WAV.
        /// Returns the raw samples as an array of shorts (interleaved if stereo).
        /// </summary>
        public static short[] ReadPcmSamples(string wavFilePath)
        {
            using var fs = new FileStream(wavFilePath, FileMode.Open, FileAccess.Read);
            using var br = new BinaryReader(fs);

            var riff = new string(br.ReadChars(4));
            if (riff != "RIFF") throw new InvalidDataException("Not a RIFF file.");
            br.ReadInt32(); // file size
            var wave = new string(br.ReadChars(4));
            if (wave != "WAVE") throw new InvalidDataException("Not a WAVE file.");

            bool fmtFound = false;
            bool dataFound = false;
            int audioFormat = 0;
            int channels = 0;
            int sampleRate = 0;
            int bitsPerSample = 0;
            int dataSize = 0;
            long dataStart = 0;

            while (fs.Position < fs.Length)
            {
                string chunkId = new string(br.ReadChars(4));
                int chunkSize = br.ReadInt32();

                if (chunkId == "fmt ")
                {
                    fmtFound = true;
                    audioFormat = br.ReadInt16();
                    channels = br.ReadInt16();
                    sampleRate = br.ReadInt32();
                    br.ReadInt32(); // byte rate
                    br.ReadInt16(); // block align
                    bitsPerSample = br.ReadInt16();

                    int remain = chunkSize - 16;
                    if (remain > 0) br.ReadBytes(remain);
                }
                else if (chunkId == "data")
                {
                    dataFound = true;
                    dataSize = chunkSize;
                    dataStart = fs.Position;
                    fs.Seek(chunkSize, SeekOrigin.Current);
                }
                else
                {
                    fs.Seek(chunkSize, SeekOrigin.Current);
                }
            }

            if (!fmtFound || !dataFound)
                throw new InvalidDataException("WAV missing fmt or data chunk.");

            if (audioFormat != 1)
                throw new InvalidDataException("Only PCM audio format is supported.");

            if (bitsPerSample != 16)
                throw new InvalidDataException("Only 16-bit PCM is supported.");

            fs.Seek(dataStart, SeekOrigin.Begin);
            int sampleCount = dataSize / 2;
            short[] samples = new short[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                samples[i] = br.ReadInt16();
            }

            return samples;
        }

        /// <summary>
        /// Writes raw 16-bit PCM samples to a WAV file with the given sample rate and channel count.
        /// </summary>
        public static void WritePcmToWav(string outputPath, short[] samples, int sampleRate, int channels)
        {
            using var fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
            WriteWavInternal(fs, samples, sampleRate, channels, leaveOpen: false);
        }

        /// <summary>
        /// Writes raw 16-bit PCM samples to the provided stream as a WAV file.
        /// The stream is left open after writing.
        /// </summary>
        public static void WritePcmToStream(Stream stream, short[] samples, int sampleRate, int channels)
        {
            WriteWavInternal(stream, samples, sampleRate, channels, leaveOpen: true);
        }

        private static void WriteWavInternal(Stream stream, short[] samples, int sampleRate, int channels, bool leaveOpen)
        {
            using var bw = new BinaryWriter(stream, System.Text.Encoding.ASCII, leaveOpen: leaveOpen);

            int byteRate = sampleRate * channels * 2;
            int blockAlign = channels * 2;
            int dataSize = samples.Length * 2;
            int fmtChunkSize = 16;
            int riffChunkSize = 4 + (8 + fmtChunkSize) + (8 + dataSize);

            bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(riffChunkSize);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));

            bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            bw.Write(fmtChunkSize);
            bw.Write((short)1); // PCM
            bw.Write((short)channels);
            bw.Write(sampleRate);
            bw.Write(byteRate);
            bw.Write((short)blockAlign);
            bw.Write((short)16);

            bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            bw.Write(dataSize);
            foreach (var s in samples)
            {
                bw.Write(s);
            }
        }

        // ---------------------------------------------------------------------
        // Delta Modulation (channel-aware)
        // ---------------------------------------------------------------------

        /// <summary>
        /// Compress using Delta Modulation. Per-channel prediction so stereo works correctly.
        /// Layout: first sample of each channel as 2 bytes, then 1 bit per sample for the remaining samples.
        /// </summary>
        public static byte[] DeltaModulation_Compress(short[] samples, int channels = 1, int delta = 500)
        {
            if (samples == null || samples.Length == 0) return Array.Empty<byte>();
            if (channels < 1) channels = 1;

            int sampleCount = samples.Length;
            int headerBytes = 2 * channels;
            int bitsNeeded = Math.Max(0, sampleCount - channels);
            int bytesForBits = (bitsNeeded + 7) / 8;
            byte[] output = new byte[headerBytes + bytesForBits];

            // Store the first sample of each channel verbatim.
            for (int c = 0; c < channels && c < sampleCount; c++)
            {
                var fb = BitConverter.GetBytes(samples[c]);
                output[c * 2] = fb[0];
                output[c * 2 + 1] = fb[1];
            }

            short[] prev = new short[channels];
            for (int c = 0; c < channels && c < sampleCount; c++) prev[c] = samples[c];

            int bitIndex = 0;
            int byteIndex = headerBytes;
            byte currentByte = 0;

            for (int i = channels; i < sampleCount; i++)
            {
                int c = i % channels;
                short cur = samples[i];
                int bit = (cur > prev[c]) ? 1 : 0;
                if (bit == 1) currentByte |= (byte)(1 << bitIndex);

                bitIndex++;
                if (bitIndex == 8)
                {
                    output[byteIndex++] = currentByte;
                    currentByte = 0;
                    bitIndex = 0;
                }

                if (bit == 1) prev[c] = (short)Math.Min(prev[c] + delta, short.MaxValue);
                else prev[c] = (short)Math.Max(prev[c] - delta, short.MinValue);
            }

            if (bitIndex > 0)
            {
                output[byteIndex++] = currentByte;
            }

            return output;
        }

        /// <summary>
        /// Decompress Delta Modulation. Requires original sample count and channel count.
        /// </summary>
        public static short[] DeltaModulation_Decompress(byte[] compressed, int sampleCount, int channels = 1, int delta = 500)
        {
            if (compressed == null || compressed.Length < 2 * channels) return Array.Empty<short>();
            if (channels < 1) channels = 1;

            short[] output = new short[sampleCount];
            short[] prev = new short[channels];

            for (int c = 0; c < channels && c < sampleCount; c++)
            {
                short first = BitConverter.ToInt16(compressed, c * 2);
                output[c] = first;
                prev[c] = first;
            }

            int bitIndex = 0;
            int byteIndex = 2 * channels;

            for (int i = channels; i < sampleCount; i++)
            {
                int c = i % channels;

                if (byteIndex >= compressed.Length)
                {
                    output[i] = prev[c]; // safety
                    continue;
                }
                int bit = (compressed[byteIndex] >> bitIndex) & 1;

                if (bit == 1) prev[c] = (short)Math.Min(prev[c] + delta, short.MaxValue);
                else prev[c] = (short)Math.Max(prev[c] - delta, short.MinValue);

                output[i] = prev[c];

                bitIndex++;
                if (bitIndex == 8)
                {
                    bitIndex = 0;
                    byteIndex++;
                }
            }

            return output;
        }

        // ---------------------------------------------------------------------
        // μ-law (nonlinear quantization) — channel-independent
        // ---------------------------------------------------------------------

        /// <summary>
        /// Compress using μ-law (mu = 255). Returns 8-bit quantized bytes.
        /// </summary>
        public static byte[] MuLaw_Compress(short[] samples, int mu = 255)
        {
            if (samples == null || samples.Length == 0) return Array.Empty<byte>();
            byte[] output = new byte[samples.Length];
            double denom = Math.Log(1 + mu);

            for (int i = 0; i < samples.Length; i++)
            {
                double x = samples[i] / 32767.0;
                double s = Math.Sign(x);
                double y = s * Math.Log(1 + mu * Math.Abs(x)) / denom;
                int q = (int)Math.Round((y + 1.0) * 0.5 * 255.0);
                q = Math.Clamp(q, 0, 255);
                output[i] = (byte)q;
            }

            return output;
        }

        /// <summary>
        /// Decompress μ-law compressed bytes back into 16-bit PCM samples.
        /// </summary>
        public static short[] MuLaw_Decompress(byte[] compressed, int mu = 255)
        {
            if (compressed == null || compressed.Length == 0) return Array.Empty<short>();
            short[] output = new short[compressed.Length];

            for (int i = 0; i < compressed.Length; i++)
            {
                double y = (compressed[i] / 255.0) * 2.0 - 1.0;
                double s = Math.Sign(y);
                double absY = Math.Abs(y);
                double x = s * (32767.0 / mu) * (Math.Pow(1 + mu, absY) - 1.0);
                long sample = (long)Math.Round(x);
                sample = Math.Clamp(sample, short.MinValue, short.MaxValue);
                output[i] = (short)sample;
            }

            return output;
        }

        // ---------------------------------------------------------------------
        // DPCM (channel-aware)
        // ---------------------------------------------------------------------

        /// <summary>
        /// Compress using DPCM. Per-channel prediction. Stores the first sample of each
        /// channel (2 bytes each), then each subsequent sample as a signed 8-bit difference.
        /// </summary>
        public static byte[] Dpcm_Compress(short[] samples, int channels = 1)
        {
            if (samples == null || samples.Length == 0) return Array.Empty<byte>();
            if (channels < 1) channels = 1;

            int sampleCount = samples.Length;
            int headerBytes = 2 * channels;
            int diffCount = Math.Max(0, sampleCount - channels);
            byte[] output = new byte[headerBytes + diffCount];

            for (int c = 0; c < channels && c < sampleCount; c++)
            {
                var fb = BitConverter.GetBytes(samples[c]);
                output[c * 2] = fb[0];
                output[c * 2 + 1] = fb[1];
            }

            short[] prev = new short[channels];
            for (int c = 0; c < channels && c < sampleCount; c++) prev[c] = samples[c];

            int outIndex = headerBytes;
            for (int i = channels; i < sampleCount; i++)
            {
                int c = i % channels;
                int diff = Math.Clamp(samples[i] - prev[c], -128, 127);
                output[outIndex++] = (byte)(sbyte)diff;

                int newPrev = prev[c] + diff;
                prev[c] = (short)Math.Clamp(newPrev, short.MinValue, short.MaxValue);
            }

            return output;
        }

        /// <summary>
        /// Decompress DPCM bytes into 16-bit PCM samples. Requires original sample count and channel count.
        /// </summary>
        public static short[] Dpcm_Decompress(byte[] compressed, int sampleCount, int channels = 1)
        {
            if (compressed == null || compressed.Length < 2 * channels) return Array.Empty<short>();
            if (channels < 1) channels = 1;

            short[] output = new short[sampleCount];
            short[] prev = new short[channels];

            for (int c = 0; c < channels && c < sampleCount; c++)
            {
                short first = BitConverter.ToInt16(compressed, c * 2);
                output[c] = first;
                prev[c] = first;
            }

            int idx = 2 * channels;
            for (int i = channels; i < sampleCount; i++)
            {
                int c = i % channels;

                if (idx >= compressed.Length)
                {
                    output[i] = prev[c];
                    continue;
                }

                sbyte diff = (sbyte)compressed[idx++];
                int cur = prev[c] + diff;
                cur = Math.Clamp(cur, short.MinValue, short.MaxValue);
                output[i] = (short)cur;
                prev[c] = (short)cur;
            }

            return output;
        }
    }
}
