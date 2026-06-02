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
        private System.Windows.Forms.ComboBox cmbCompressionAlgorithms;
        private System.Windows.Forms.Label lblCompressionTitle;
        private System.Windows.Forms.Button btnCompress;
        private System.Windows.Forms.Button btnDecompress;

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
            btnBrowse = new Button();
            lblFilePath = new Label();
            pnlDropArea = new Panel();
            lblDropHint = new Label();
            grpProperties = new GroupBox();
            lblFileSizeTitle = new Label();
            lblDurationTitle = new Label();
            lblSampleRateTitle = new Label();
            lblChannelsTitle = new Label();
            lblBitRateTitle = new Label();
            lblEncodingTitle = new Label();
            lblFileSize = new Label();
            lblDuration = new Label();
            lblSampleRate = new Label();
            lblChannels = new Label();
            lblBitRate = new Label();
            lblEncoding = new Label();
            btnPlay = new Button();
            btnStop = new Button();
            openFileDialog1 = new OpenFileDialog();
            groupBox1 = new GroupBox();
            cmbCompressionAlgorithms = new ComboBox();
            lblCompressionTitle = new Label();
            btnCompress = new Button();
            btnDecompress = new Button();
            pnlDropArea.SuspendLayout();
            grpProperties.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(274, 20);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(100, 30);
            btnBrowse.TabIndex = 0;
            btnBrowse.Text = "Browse...";
            btnBrowse.Click += btnBrowse_Click;
            // 
            // lblFilePath
            // 
            lblFilePath.AutoEllipsis = true;
            lblFilePath.Location = new Point(389, 27);
            lblFilePath.Name = "lblFilePath";
            lblFilePath.Size = new Size(450, 20);
            lblFilePath.TabIndex = 1;
            lblFilePath.Text = "No file selected";
            // 
            // pnlDropArea
            // 
            pnlDropArea.AllowDrop = true;
            pnlDropArea.BackColor = Color.WhiteSmoke;
            pnlDropArea.BorderStyle = BorderStyle.FixedSingle;
            pnlDropArea.Controls.Add(lblDropHint);
            pnlDropArea.Location = new Point(274, 65);
            pnlDropArea.Name = "pnlDropArea";
            pnlDropArea.Size = new Size(565, 90);
            pnlDropArea.TabIndex = 2;
            pnlDropArea.DragDrop += pnlDropArea_DragDrop;
            pnlDropArea.DragEnter += pnlDropArea_DragEnter;
            // 
            // lblDropHint
            // 
            lblDropHint.Dock = DockStyle.Fill;
            lblDropHint.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblDropHint.ForeColor = Color.Gray;
            lblDropHint.Location = new Point(0, 0);
            lblDropHint.Name = "lblDropHint";
            lblDropHint.Size = new Size(563, 88);
            lblDropHint.TabIndex = 0;
            lblDropHint.Text = "Drag & Drop an audio file here";
            lblDropHint.TextAlign = ContentAlignment.MiddleCenter;
     //       lblDropHint.Click += lblDropHint_Click;
            // 
            // grpProperties
            // 
            grpProperties.Controls.Add(lblFileSizeTitle);
            grpProperties.Controls.Add(lblDurationTitle);
            grpProperties.Controls.Add(lblSampleRateTitle);
            grpProperties.Controls.Add(lblChannelsTitle);
            grpProperties.Controls.Add(lblBitRateTitle);
            grpProperties.Controls.Add(lblEncodingTitle);
            grpProperties.Controls.Add(lblFileSize);
            grpProperties.Controls.Add(lblDuration);
            grpProperties.Controls.Add(lblSampleRate);
            grpProperties.Controls.Add(lblChannels);
            grpProperties.Controls.Add(lblBitRate);
            grpProperties.Controls.Add(lblEncoding);
            grpProperties.Location = new Point(274, 185);
            grpProperties.Name = "grpProperties";
            grpProperties.Size = new Size(565, 180);
            grpProperties.TabIndex = 3;
            grpProperties.TabStop = false;
            grpProperties.Text = "File Properties";
            // 
            // lblFileSizeTitle
            // 
            lblFileSizeTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFileSizeTitle.Location = new Point(20, 30);
            lblFileSizeTitle.Name = "lblFileSizeTitle";
            lblFileSizeTitle.Size = new Size(110, 20);
            lblFileSizeTitle.TabIndex = 0;
            lblFileSizeTitle.Text = "File Size:";
            // 
            // lblDurationTitle
            // 
            lblDurationTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDurationTitle.Location = new Point(20, 55);
            lblDurationTitle.Name = "lblDurationTitle";
            lblDurationTitle.Size = new Size(110, 20);
            lblDurationTitle.TabIndex = 1;
            lblDurationTitle.Text = "Duration:";
            // 
            // lblSampleRateTitle
            // 
            lblSampleRateTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSampleRateTitle.Location = new Point(20, 80);
            lblSampleRateTitle.Name = "lblSampleRateTitle";
            lblSampleRateTitle.Size = new Size(110, 20);
            lblSampleRateTitle.TabIndex = 2;
            lblSampleRateTitle.Text = "Sample Rate:";
            // 
            // lblChannelsTitle
            // 
            lblChannelsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblChannelsTitle.Location = new Point(20, 105);
            lblChannelsTitle.Name = "lblChannelsTitle";
            lblChannelsTitle.Size = new Size(110, 20);
            lblChannelsTitle.TabIndex = 3;
            lblChannelsTitle.Text = "Channels:";
            // 
            // lblBitRateTitle
            // 
            lblBitRateTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBitRateTitle.Location = new Point(20, 130);
            lblBitRateTitle.Name = "lblBitRateTitle";
            lblBitRateTitle.Size = new Size(110, 20);
            lblBitRateTitle.TabIndex = 4;
            lblBitRateTitle.Text = "Bit Rate:";
            // 
            // lblEncodingTitle
            // 
            lblEncodingTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEncodingTitle.Location = new Point(20, 155);
            lblEncodingTitle.Name = "lblEncodingTitle";
            lblEncodingTitle.Size = new Size(110, 20);
            lblEncodingTitle.TabIndex = 5;
            lblEncodingTitle.Text = "Encoding:";
            // 
            // lblFileSize
            // 
            lblFileSize.Location = new Point(140, 30);
            lblFileSize.Name = "lblFileSize";
            lblFileSize.Size = new Size(400, 20);
            lblFileSize.TabIndex = 6;
            lblFileSize.Text = "-";
            // 
            // lblDuration
            // 
            lblDuration.Location = new Point(140, 55);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(400, 20);
            lblDuration.TabIndex = 7;
            lblDuration.Text = "-";
            // 
            // lblSampleRate
            // 
            lblSampleRate.Location = new Point(140, 80);
            lblSampleRate.Name = "lblSampleRate";
            lblSampleRate.Size = new Size(400, 20);
            lblSampleRate.TabIndex = 8;
            lblSampleRate.Text = "-";
            // 
            // lblChannels
            // 
            lblChannels.Location = new Point(140, 105);
            lblChannels.Name = "lblChannels";
            lblChannels.Size = new Size(400, 20);
            lblChannels.TabIndex = 9;
            lblChannels.Text = "-";
            // 
            // lblBitRate
            // 
            lblBitRate.Location = new Point(140, 130);
            lblBitRate.Name = "lblBitRate";
            lblBitRate.Size = new Size(400, 20);
            lblBitRate.TabIndex = 10;
            lblBitRate.Text = "-";
            // 
            // lblEncoding
            // 
            lblEncoding.Location = new Point(140, 155);
            lblEncoding.Name = "lblEncoding";
            lblEncoding.Size = new Size(400, 20);
            lblEncoding.TabIndex = 11;
            lblEncoding.Text = "-";
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(6, 17);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(198, 35);
            btnPlay.TabIndex = 4;
            btnPlay.Text = "Play";
            btnPlay.Click += btnPlay_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(6, 58);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(198, 35);
            btnStop.TabIndex = 5;
            btnStop.Text = "Stop";
            btnStop.Click += btnStop_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "Audio Files|*.wav;*.mp3|All Files|*.*";
            openFileDialog1.Title = "Select an audio file";
          //  openFileDialog1.FileOk += openFileDialog1_FileOk;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbCompressionAlgorithms);
            groupBox1.Controls.Add(lblCompressionTitle);
            groupBox1.Controls.Add(btnCompress);
            groupBox1.Controls.Add(btnDecompress);
            groupBox1.Controls.Add(btnPlay);
            groupBox1.Controls.Add(btnStop);
            groupBox1.Location = new Point(22, 20);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(210, 385);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
        //    groupBox1.Enter += groupBox1_Enter;
            // 
            // cmbCompressionAlgorithms
            // 
            cmbCompressionAlgorithms.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCompressionAlgorithms.FormattingEnabled = true;
            cmbCompressionAlgorithms.Items.AddRange(new object[] { "Delta Modulation", "Nonlinear Quantization", "Differential Pulse Code Modulation " });
            cmbCompressionAlgorithms.Location = new Point(0, 119);
            cmbCompressionAlgorithms.Name = "cmbCompressionAlgorithms";
            cmbCompressionAlgorithms.Size = new Size(198, 28);
            cmbCompressionAlgorithms.TabIndex = 8;
            // 
            // lblCompressionTitle
            // 
            lblCompressionTitle.Location = new Point(0, 96);
            lblCompressionTitle.Name = "lblCompressionTitle";
            lblCompressionTitle.Size = new Size(198, 20);
            lblCompressionTitle.TabIndex = 7;
            lblCompressionTitle.Text = "compression algorithms:";
            // 
            // btnCompress
            // 
            btnCompress.Location = new Point(0, 165);
            btnCompress.Name = "btnCompress";
            btnCompress.Size = new Size(198, 35);
            btnCompress.TabIndex = 6;
            btnCompress.Text = "Compress";
            btnCompress.Click += btnCompress_Click;
            // 
            // btnDecompress
            // 
            btnDecompress.Enabled = false;
            btnDecompress.Location = new Point(0, 205);
            btnDecompress.Name = "btnDecompress";
            btnDecompress.Size = new Size(198, 35);
            btnDecompress.TabIndex = 13;
            btnDecompress.Text = "Decompress";
            btnDecompress.Click += btnDecompress_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(864, 425);
            Controls.Add(groupBox1);
            Controls.Add(btnBrowse);
            Controls.Add(lblFilePath);
            Controls.Add(pnlDropArea);
            Controls.Add(grpProperties);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Audio File Preview";
            FormClosing += Form1_FormClosing;
            pnlDropArea.ResumeLayout(false);
            grpProperties.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
    }
}
