using NAudio.Wave;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Charting = System.Windows.Forms.DataVisualization.Charting;
namespace audio_compression_app
{
    public partial class Form1 : Form
    {
        private string? _currentFilePath;
        //8
        private CancellationTokenSource? _cts;

        private IWavePlayer? _outputDevice;
        private AudioFileReader? _audioReader;
        // In-memory reader for decompressed streams
        private WaveStream? _memoryWaveStream;
        private int _workingSampleRate;
        private int _usedStepOrLevel;
        private string _decompressedFilePath = "";

        // Compression state
        private byte[]? _compressedData;
        private int _originalSampleCount;
        private int _originalSampleRate;
        private int _originalChannels;
        private string? _decompressedOutputPath;

        // Remember which algorithm was actually used during compression,
        // so decompression can't be broken by the user changing the ComboBox afterwards.
        private string? _usedAlgorithm;
        // Remember the delta value used for Delta Modulation
        private int _usedDelta = 500;
        //9
        private int _defaultQuantizationStep = 500;
        private string _defaultSamplingRate = "Default";
        private int _defaultAlgorithmIndex = -1;
        private static readonly string[] AllowedExtensions = { ".wav", ".mp3" };

        public Form1()
        {
            InitializeComponent();
            lblDropHint.AllowDrop = true;
            lblDropHint.DragEnter += pnlDropArea_DragEnter;
            lblDropHint.DragDrop += pnlDropArea_DragDrop;
           
        }

        private void btnBrowse_Click(object? sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                LoadFile(openFileDialog1.FileName);
            }
        }

        private void pnlDropArea_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void pnlDropArea_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data == null) return;

            string[]? files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files != null && files.Length > 0)
            {
                LoadFile(files[0]);
            }
        }

        private void LoadFile(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            if (Array.IndexOf(AllowedExtensions, ext) < 0)
            {
                MessageBox.Show("Unsupported file format. Please choose a WAV or MP3 file.",
                                "Unsupported Format",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            StopPlayback();

            _currentFilePath = path;
            lblFilePath.Text = path;

            // Reset any previous compression state when a new file is loaded
            _compressedData = null;
            _usedAlgorithm = null;
            try { btnDecompress.Enabled = false; } catch { }

            DisplayProperties();
            //9
            _defaultQuantizationStep = (int)numericUpDown1.Value;
            _defaultSamplingRate = comSamplingRate.Text;
            _defaultAlgorithmIndex = cmbCompressionAlgorithms.SelectedIndex;
        }

        private void DisplayProperties()
        {
            if (string.IsNullOrEmpty(_currentFilePath)) return;
           
            try
            {
                FileInfo info = new FileInfo(_currentFilePath);
                double sizeInKB = info.Length / 1024.0;
                lblFileSize.Text = sizeInKB.ToString("0.00") + " KB";

                using (var reader = new AudioFileReader(_currentFilePath))
                {
                    TimeSpan duration = reader.TotalTime;
                    lblDuration.Text = string.Format("{0:D2}:{1:D2}:{2:D2}",
                                                     (int)duration.TotalHours,
                                                     duration.Minutes,
                                                     duration.Seconds);

                    lblSampleRate.Text = reader.WaveFormat.SampleRate + " Hz";

                    int channels = reader.WaveFormat.Channels;
                    string channelText = channels.ToString();
                    if (channels == 1) channelText += " (Mono)";
                    else if (channels == 2) channelText += " (Stereo)";
                    lblChannels.Text = channelText;

                    if (reader.TotalTime.TotalSeconds > 0)
                    {
                        double bitRateKbps = (info.Length * 8.0) / reader.TotalTime.TotalSeconds / 1000.0;
                        lblBitRate.Text = bitRateKbps.ToString("0") + " kbps";
                    }
                    else
                    {
                        lblBitRate.Text = "-";
                    }

                    lblEncoding.Text = reader.WaveFormat.Encoding.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not read audio properties:\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnPlay_Click(object? sender, EventArgs e)
        {
            string fileToPlay = !string.IsNullOrEmpty(_decompressedFilePath) ? _decompressedFilePath : _currentFilePath;

            if (string.IsNullOrEmpty(fileToPlay))
            {
                MessageBox.Show("Please select or decompress an audio file first.",
                                "No File",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }

            try
            {
                StopPlayback();

                _audioReader = new AudioFileReader(fileToPlay);
                _outputDevice = new WaveOutEvent();
                _outputDevice.Init(_audioReader);
                _outputDevice.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not play the audio file:\n" + ex.Message,
                                "Playback Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                StopPlayback();
            }
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            StopPlayback();
        }

        private void StopPlayback()
        {
            if (_outputDevice != null)
            {
                _outputDevice.Stop();
                _outputDevice.Dispose();
                _outputDevice = null;
            }

            if (_audioReader != null)
            {
                _audioReader.Dispose();
                _audioReader = null;
            }

            if (_memoryWaveStream != null)
            {
                _memoryWaveStream.Dispose();
                _memoryWaveStream = null;
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            StopPlayback();
        }

        private async void btnCompress_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath)) return;
            //8
            _cts = new CancellationTokenSource();
            btnCancel.Enabled = true;

            string ext = Path.GetExtension(_currentFilePath).ToLowerInvariant();
            if (ext != ".wav")
            {
                MessageBox.Show("Compression supports 16-bit PCM WAV files only.", "Unsupported", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //8
                btnCancel.Enabled = false;  
                _cts?.Dispose();
                _cts = null;
                return;
            }

            short[] originalSamples;
            try {
                originalSamples = AudioCompressor.ReadPcmSamples(_currentFilePath);
            }
            catch (Exception ex){
                MessageBox.Show("Failed to read WAV: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try {
                using (var reader = new AudioFileReader(_currentFilePath)){
                    _originalSampleRate = reader.WaveFormat.SampleRate;
                    _originalChannels = reader.WaveFormat.Channels;
                }
           }
            catch{
                _originalSampleRate = 44100;
                _originalChannels = 1;
            }

            _workingSampleRate = _originalSampleRate;
            string selectedRate = comSamplingRate.SelectedItem?.ToString() ?? comSamplingRate.Text;

            if (!string.IsNullOrEmpty(selectedRate) && !selectedRate.Contains("Default"))
            {
                string numericPart = new string(selectedRate.Where(char.IsDigit).ToArray());
                if (int.TryParse(numericPart, out int targetRate))
                {
                    _workingSampleRate = targetRate;
                }
            }

            int stepValue = (int)numericUpDown1.Value;
            if (stepValue <= 0) stepValue = 256;

            string selectedAlgo = cmbCompressionAlgorithms.SelectedItem?.ToString() ?? cmbCompressionAlgorithms.Text;
            if (string.IsNullOrEmpty(selectedAlgo))
            {
                selectedAlgo = "DPCM";
            }

            short[] processedSamples = AudioCompressor.Resample(originalSamples, _originalSampleRate, _workingSampleRate, _originalChannels);

            pbCompression.Value = 0;
            chartCompression.Series[0].Points.Clear();
            chartSpeed.Series[0].Points.Clear();

            chartCompression.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            chartSpeed.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

            var progressIndicator = new Progress<CompressionUpdate>(update =>
            {
                pbCompression.Value = update.Percent;
                chartCompression.Series[0].Points.AddY(update.CompressionRatio); 
                chartSpeed.Series[0].Points.AddY(update.ProcessingSpeed);   
            });
       

            btnCompress.Enabled = false;
            byte[] compressed = Array.Empty<byte>();

            _usedAlgorithm = selectedAlgo;
            _usedStepOrLevel = stepValue;

            string reportMsg = "";
            var stopwatch = Stopwatch.StartNew();
            try
            {
                if (selectedAlgo.Contains("Delta"))
                {
                    compressed = await Task.Run(() =>
                        AudioCompressor.DeltaModulation_Compress(processedSamples, _originalChannels, stepValue, progressIndicator, _cts.Token)
                    );
                }
                else if (selectedAlgo.Contains("Nonlinear") || selectedAlgo.Contains("mu"))
                {
                    compressed = await Task.Run(() =>
                        AudioCompressor.MuLaw_Compress(processedSamples, stepValue, progressIndicator, _cts.Token)
                    );
                }
                else
                {
                    compressed = await Task.Run(() =>
                        AudioCompressor.Dpcm_Compress(processedSamples, _originalChannels, progressIndicator, _cts.Token)
                    );
                }
                stopwatch.Stop();

                _compressedData = compressed;
                _originalSampleCount = processedSamples.Length;

                double originalKB = originalSamples.Length * 2.0 / 1024.0;
                double compressedKB = compressed.Length / 1024.0;
                double ratio = (compressed.Length * 100.0) / (originalSamples.Length * 2.0);
                double savings = 100.0 - ratio;

                double durationSec = (double)_originalSampleCount / _workingSampleRate;
                double originalBitRate = (_workingSampleRate * _originalChannels * 16) / 1000.0;
                double compressedBitRate = (durationSec > 0) ? ((compressed.Length * 8) / durationSec / 1000.0) : 0;

                reportMsg = $"Algorithm: {selectedAlgo}\n" +
                   $"Original Size: {originalKB:0.00} KB\n" +
                   $"Compressed Size: {compressedKB:0.00} KB\n" +
                   $"Compression Ratio: {ratio:0.00}%\n" +
                   $"Savings: {savings:0.00}%\n" +
                   $"Time Taken: {stopwatch.ElapsedMilliseconds} ms\n" +
                   $"Quantization Step / Levels: {stepValue}\n" +
                   $"Sample Rate: {_workingSampleRate} Hz\n" +
                   $"Original Bit Rate: {originalBitRate:0.00} kbps\n" +
                   $"Compressed Bit Rate: {compressedBitRate:0.00} kbps";

                btnDecompress.Enabled = (_compressedData != null);
                btnSave.Enabled = (_compressedData != null);
            }
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error during compression: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            //finally
            //{
            //    btnCompress.Enabled = true;
            //}
            //8
            catch (OperationCanceledException)
            {
                pbCompression.Value = 0;
                MessageBox.Show("The compression process was cancelled.", "Cancelled",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during compression: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
            finally
            {
                btnCompress.Enabled = true;
                btnCancel.Enabled = false; 
                _cts?.Dispose();            
                _cts = null;                
            }
            if (!string.IsNullOrEmpty(reportMsg))
            {
                MessageBox.Show(reportMsg, "Compression Report",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void btnDecompress_Click(object? sender, EventArgs e)
        {
            if (_compressedData == null || _compressedData.Length == 0)
            {
                MessageBox.Show("No compressed data available. Please compress a file first.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string? selected = _usedAlgorithm;
            if (string.IsNullOrEmpty(selected))
            {
                MessageBox.Show("No algorithm was recorded from the compression step.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Debug.WriteLine($"Decompress button pressed. Using algorithm: {selected}");
            Console.WriteLine($"Decompress: Using algorithm: {selected}");

            short[] reconstructed;
            if (selected.Contains("Delta", StringComparison.OrdinalIgnoreCase))
            {
                reconstructed = AudioCompressor.DeltaModulation_Decompress(_compressedData, _originalSampleCount, _originalChannels, _usedStepOrLevel);
            }
            else if (selected.Contains("Nonlinear", StringComparison.OrdinalIgnoreCase) ||
                     selected.Contains("mu", StringComparison.OrdinalIgnoreCase))
            {
                reconstructed = AudioCompressor.MuLaw_Decompress(_compressedData);
            }
            else
            {
                reconstructed = AudioCompressor.Dpcm_Decompress(_compressedData, _originalSampleCount, _originalChannels);
            }

            if (reconstructed == null || reconstructed.Length == 0)
            {
                MessageBox.Show("Decompression failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var ms = new MemoryStream();

                AudioCompressor.WritePcmToStream(ms, reconstructed, _workingSampleRate, _originalChannels);
                ms.Position = 0;

                StopPlayback();

                var reader = new WaveFileReader(ms);
                _memoryWaveStream = reader;

                _outputDevice = new WaveOutEvent();
                _outputDevice.Init(_memoryWaveStream);
                _outputDevice.Play();

                MessageBox.Show("Decompressed in memory and started playback",
                                "Decompression Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to decompress to memory/play: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comSamplingRate_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void chart2_Click(object sender, EventArgs e)
        {

        }

        private void pbCompression_Click(object sender, EventArgs e)
        {

        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void chartCompression_Click(object sender, EventArgs e)
        {

        }

        private void chartSpeed_Click(object sender, EventArgs e)
        {

        }
        private void btnCancel_Click(object? sender, EventArgs e)
        {
            _cts?.Cancel();
            btnCancel.Enabled = false;
        }
        // 9
        private void btnReset_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                MessageBox.Show("No file loaded to reset.", "Reset",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            StopPlayback();

           
            _compressedData = null;
            _usedAlgorithm = null;
            _decompressedFilePath = "";
            _workingSampleRate = _originalSampleRate;

         
            numericUpDown1.Value = 500;
            comSamplingRate.Text = "Default";
            cmbCompressionAlgorithms.SelectedIndex = -1;

         
            pbCompression.Value = 0;
            chartCompression.Series[0].Points.Clear();
            chartSpeed.Series[0].Points.Clear();

          
            btnDecompress.Enabled = false;
            btnCancel.Enabled = false;
            if (btnSave != null) btnSave.Enabled = false;

            DisplayProperties();

            MessageBox.Show("File has been reset to its original state.",
                            "Reset Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (_compressedData == null || _compressedData.Length == 0)
            {
                MessageBox.Show("No compressed data available to save.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Compressed Audio|*.cmp";
                sfd.Title = "Save Compressed Audio File";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllBytes(sfd.FileName, _compressedData);
                        MessageBox.Show("File saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to save file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
