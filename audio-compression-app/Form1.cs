using System;
using System.IO;
using System.Windows.Forms;
using NAudio.Wave;

namespace audio_compression_app
{
    public partial class Form1 : Form
    {
        private string? _currentFilePath;

        private IWavePlayer? _outputDevice;
        private AudioFileReader? _audioReader;

        private static readonly string[] AllowedExtensions = { ".wav", ".mp3" };

        public Form1()
        {
            InitializeComponent();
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

            DisplayProperties();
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
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                MessageBox.Show("Please select an audio file first.",
                                "No File",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                return;
            }

            try
            {
                StopPlayback();

                _audioReader = new AudioFileReader(_currentFilePath);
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
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            StopPlayback();
        }
    }
}
