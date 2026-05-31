namespace audio_compression_app
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblFilePath;
        private System.Windows.Forms.Panel pnlDropArea;
        private System.Windows.Forms.Label lblDropHint;
        private System.Windows.Forms.GroupBox grpProperties;
        private System.Windows.Forms.Label lblFileSizeTitle;
        private System.Windows.Forms.Label lblDurationTitle;
        private System.Windows.Forms.Label lblSampleRateTitle;
        private System.Windows.Forms.Label lblChannelsTitle;
        private System.Windows.Forms.Label lblBitRateTitle;
        private System.Windows.Forms.Label lblEncodingTitle;
        private System.Windows.Forms.Label lblFileSize;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.Label lblSampleRate;
        private System.Windows.Forms.Label lblChannels;
        private System.Windows.Forms.Label lblBitRate;
        private System.Windows.Forms.Label lblEncoding;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.lblFilePath = new System.Windows.Forms.Label();
            this.pnlDropArea = new System.Windows.Forms.Panel();
            this.lblDropHint = new System.Windows.Forms.Label();
            this.grpProperties = new System.Windows.Forms.GroupBox();
            this.lblFileSizeTitle = new System.Windows.Forms.Label();
            this.lblDurationTitle = new System.Windows.Forms.Label();
            this.lblSampleRateTitle = new System.Windows.Forms.Label();
            this.lblChannelsTitle = new System.Windows.Forms.Label();
            this.lblBitRateTitle = new System.Windows.Forms.Label();
            this.lblEncodingTitle = new System.Windows.Forms.Label();
            this.lblFileSize = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.lblSampleRate = new System.Windows.Forms.Label();
            this.lblChannels = new System.Windows.Forms.Label();
            this.lblBitRate = new System.Windows.Forms.Label();
            this.lblEncoding = new System.Windows.Forms.Label();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();

            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Text = "Browse...";
            this.btnBrowse.Location = new System.Drawing.Point(20, 20);
            this.btnBrowse.Size = new System.Drawing.Size(100, 30);
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);

            this.lblFilePath.Name = "lblFilePath";
            this.lblFilePath.Text = "No file selected";
            this.lblFilePath.Location = new System.Drawing.Point(135, 27);
            this.lblFilePath.Size = new System.Drawing.Size(450, 20);
            this.lblFilePath.AutoEllipsis = true;

            this.pnlDropArea.Name = "pnlDropArea";
            this.pnlDropArea.Location = new System.Drawing.Point(20, 65);
            this.pnlDropArea.Size = new System.Drawing.Size(565, 90);
            this.pnlDropArea.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlDropArea.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDropArea.AllowDrop = true;
            this.pnlDropArea.Controls.Add(this.lblDropHint);
            this.pnlDropArea.DragEnter += new System.Windows.Forms.DragEventHandler(this.pnlDropArea_DragEnter);
            this.pnlDropArea.DragDrop += new System.Windows.Forms.DragEventHandler(this.pnlDropArea_DragDrop);

            this.lblDropHint.Name = "lblDropHint";
            this.lblDropHint.Text = "Drag & Drop an audio file here";
            this.lblDropHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDropHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDropHint.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblDropHint.ForeColor = System.Drawing.Color.Gray;

            this.grpProperties.Name = "grpProperties";
            this.grpProperties.Text = "File Properties";
            this.grpProperties.Location = new System.Drawing.Point(20, 170);
            this.grpProperties.Size = new System.Drawing.Size(565, 180);
            this.grpProperties.Controls.Add(this.lblFileSizeTitle);
            this.grpProperties.Controls.Add(this.lblDurationTitle);
            this.grpProperties.Controls.Add(this.lblSampleRateTitle);
            this.grpProperties.Controls.Add(this.lblChannelsTitle);
            this.grpProperties.Controls.Add(this.lblBitRateTitle);
            this.grpProperties.Controls.Add(this.lblEncodingTitle);
            this.grpProperties.Controls.Add(this.lblFileSize);
            this.grpProperties.Controls.Add(this.lblDuration);
            this.grpProperties.Controls.Add(this.lblSampleRate);
            this.grpProperties.Controls.Add(this.lblChannels);
            this.grpProperties.Controls.Add(this.lblBitRate);
            this.grpProperties.Controls.Add(this.lblEncoding);

            this.lblFileSizeTitle.Name = "lblFileSizeTitle";
            this.lblFileSizeTitle.Text = "File Size:";
            this.lblFileSizeTitle.Location = new System.Drawing.Point(20, 30);
            this.lblFileSizeTitle.Size = new System.Drawing.Size(110, 20);
            this.lblFileSizeTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblDurationTitle.Name = "lblDurationTitle";
            this.lblDurationTitle.Text = "Duration:";
            this.lblDurationTitle.Location = new System.Drawing.Point(20, 55);
            this.lblDurationTitle.Size = new System.Drawing.Size(110, 20);
            this.lblDurationTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblSampleRateTitle.Name = "lblSampleRateTitle";
            this.lblSampleRateTitle.Text = "Sample Rate:";
            this.lblSampleRateTitle.Location = new System.Drawing.Point(20, 80);
            this.lblSampleRateTitle.Size = new System.Drawing.Size(110, 20);
            this.lblSampleRateTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblChannelsTitle.Name = "lblChannelsTitle";
            this.lblChannelsTitle.Text = "Channels:";
            this.lblChannelsTitle.Location = new System.Drawing.Point(20, 105);
            this.lblChannelsTitle.Size = new System.Drawing.Size(110, 20);
            this.lblChannelsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblBitRateTitle.Name = "lblBitRateTitle";
            this.lblBitRateTitle.Text = "Bit Rate:";
            this.lblBitRateTitle.Location = new System.Drawing.Point(20, 130);
            this.lblBitRateTitle.Size = new System.Drawing.Size(110, 20);
            this.lblBitRateTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblEncodingTitle.Name = "lblEncodingTitle";
            this.lblEncodingTitle.Text = "Encoding:";
            this.lblEncodingTitle.Location = new System.Drawing.Point(20, 155);
            this.lblEncodingTitle.Size = new System.Drawing.Size(110, 20);
            this.lblEncodingTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblFileSize.Name = "lblFileSize";
            this.lblFileSize.Text = "-";
            this.lblFileSize.Location = new System.Drawing.Point(140, 30);
            this.lblFileSize.Size = new System.Drawing.Size(400, 20);

            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Text = "-";
            this.lblDuration.Location = new System.Drawing.Point(140, 55);
            this.lblDuration.Size = new System.Drawing.Size(400, 20);

            this.lblSampleRate.Name = "lblSampleRate";
            this.lblSampleRate.Text = "-";
            this.lblSampleRate.Location = new System.Drawing.Point(140, 80);
            this.lblSampleRate.Size = new System.Drawing.Size(400, 20);

            this.lblChannels.Name = "lblChannels";
            this.lblChannels.Text = "-";
            this.lblChannels.Location = new System.Drawing.Point(140, 105);
            this.lblChannels.Size = new System.Drawing.Size(400, 20);

            this.lblBitRate.Name = "lblBitRate";
            this.lblBitRate.Text = "-";
            this.lblBitRate.Location = new System.Drawing.Point(140, 130);
            this.lblBitRate.Size = new System.Drawing.Size(400, 20);

            this.lblEncoding.Name = "lblEncoding";
            this.lblEncoding.Text = "-";
            this.lblEncoding.Location = new System.Drawing.Point(140, 155);
            this.lblEncoding.Size = new System.Drawing.Size(400, 20);

            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Text = "Play";
            this.btnPlay.Location = new System.Drawing.Point(20, 370);
            this.btnPlay.Size = new System.Drawing.Size(100, 35);
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);

            this.btnStop.Name = "btnStop";
            this.btnStop.Text = "Stop";
            this.btnStop.Location = new System.Drawing.Point(135, 370);
            this.btnStop.Size = new System.Drawing.Size(100, 35);
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);

            this.openFileDialog1.Filter = "Audio Files|*.wav;*.mp3|All Files|*.*";
            this.openFileDialog1.Title = "Select an audio file";

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(610, 425);
            this.Text = "Audio File Preview";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.lblFilePath);
            this.Controls.Add(this.pnlDropArea);
            this.Controls.Add(this.grpProperties);
            this.Controls.Add(this.btnPlay);
            this.Controls.Add(this.btnStop);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
        }

        #endregion
    }
}
