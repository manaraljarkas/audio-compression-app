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
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnSave;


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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title3 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title4 = new System.Windows.Forms.DataVisualization.Charting.Title();
            openFileDialog1 = new OpenFileDialog();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            NumQuantizationStep = new GroupBox();
            label2 = new Label();
            comSamplingRate = new ComboBox();
            label1 = new Label();
            numericUpDown1 = new NumericUpDown();
            cmbCompressionAlgorithms = new ComboBox();
            lblCompressionTitle = new Label();
            btnCompress = new Button();
            btnDecompress = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            btnReset = new Button();
            btnPlay = new Button();
            btnStop = new Button();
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
            tabPage2 = new TabPage();
            label3 = new Label();
            chartSpeed = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chartCompression = new System.Windows.Forms.DataVisualization.Charting.Chart();
            pbCompression = new ProgressBar();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            NumQuantizationStep.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            pnlDropArea.SuspendLayout();
            grpProperties.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartSpeed).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartCompression).BeginInit();
            SuspendLayout();
            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "Audio Files|*.wav;*.mp3|All Files|*.*";
            openFileDialog1.Title = "Select an audio file";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(-2, 6);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1092, 650);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(NumQuantizationStep);
            tabPage1.Controls.Add(btnBrowse);
            tabPage1.Controls.Add(btnSave);
            tabPage1.Controls.Add(lblFilePath);
            tabPage1.Controls.Add(pnlDropArea);
            tabPage1.Controls.Add(grpProperties);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1084, 620);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Compression Control";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // NumQuantizationStep
            // 
            NumQuantizationStep.Controls.Add(label2);
            NumQuantizationStep.Controls.Add(comSamplingRate);
            NumQuantizationStep.Controls.Add(label1);
            NumQuantizationStep.Controls.Add(numericUpDown1);
            NumQuantizationStep.Controls.Add(cmbCompressionAlgorithms);
            NumQuantizationStep.Controls.Add(lblCompressionTitle);
            NumQuantizationStep.Controls.Add(btnCompress);
            NumQuantizationStep.Controls.Add(btnDecompress);
            NumQuantizationStep.Controls.Add(btnSave);
            NumQuantizationStep.Controls.Add(btnCancel);
            NumQuantizationStep.Controls.Add(btnReset);
            NumQuantizationStep.Controls.Add(btnPlay);
            NumQuantizationStep.Controls.Add(btnStop);
            NumQuantizationStep.Location = new Point(32, 7);
            NumQuantizationStep.Margin = new Padding(4);
            NumQuantizationStep.Name = "NumQuantizationStep";
            NumQuantizationStep.Padding = new Padding(4);
            NumQuantizationStep.Size = new Size(262, 590);
            NumQuantizationStep.TabIndex = 17;
            NumQuantizationStep.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(46, 366);
            label2.Name = "label2";
            label2.Size = new Size(122, 25);
            label2.TabIndex = 17;
            label2.Text = "Sampling rate";
            // 
            // comSamplingRate
            // 
            comSamplingRate.FormattingEnabled = true;
            comSamplingRate.Items.AddRange(new object[] { "Default", "8000 Hz", "11025 Hz", "22050 Hz", "44100 Hz" });
            comSamplingRate.Location = new Point(0, 392);
            comSamplingRate.Name = "comSamplingRate";
            comSamplingRate.Size = new Size(246, 33);
            comSamplingRate.TabIndex = 16;
            comSamplingRate.Text = "Default";
            comSamplingRate.Click += comSamplingRate_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(37, 305);
            label1.Name = "label1";
            label1.Size = new Size(153, 25);
            label1.TabIndex = 15;
            label1.Text = "Quantization Step";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(2, 331);
            numericUpDown1.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(246, 31);
            numericUpDown1.TabIndex = 14;
            numericUpDown1.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // cmbCompressionAlgorithms
            // 
            cmbCompressionAlgorithms.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCompressionAlgorithms.FormattingEnabled = true;
            cmbCompressionAlgorithms.Items.AddRange(new object[] { "Delta Modulation", "Nonlinear Quantization", "Differential Pulse Code Modulation " });
            cmbCompressionAlgorithms.Location = new Point(0, 149);
            cmbCompressionAlgorithms.Margin = new Padding(4);
            cmbCompressionAlgorithms.Name = "cmbCompressionAlgorithms";
            cmbCompressionAlgorithms.Size = new Size(246, 33);
            cmbCompressionAlgorithms.TabIndex = 8;
            cmbCompressionAlgorithms.CursorChanged += comSamplingRate_SelectedIndexChanged;
            cmbCompressionAlgorithms.Click += comSamplingRate_SelectedIndexChanged;
            // 
            // lblCompressionTitle
            // 
            lblCompressionTitle.Location = new Point(0, 120);
            lblCompressionTitle.Margin = new Padding(4, 0, 4, 0);
            lblCompressionTitle.Name = "lblCompressionTitle";
            lblCompressionTitle.Size = new Size(248, 25);
            lblCompressionTitle.TabIndex = 7;
            lblCompressionTitle.Text = "compression algorithms:";
            // 
            // btnCompress
            // 
            btnCompress.Location = new Point(0, 206);
            btnCompress.Margin = new Padding(4);
            btnCompress.Name = "btnCompress";
            btnCompress.Size = new Size(248, 44);
            btnCompress.TabIndex = 6;
            btnCompress.Text = "Compress";
            btnCompress.Click += btnCompress_Click;
            // 
            // btnDecompress
            // 
            btnDecompress.Enabled = false;
            btnDecompress.Location = new Point(0, 256);
            btnDecompress.Margin = new Padding(4);
            btnDecompress.Name = "btnDecompress";
            btnDecompress.Size = new Size(248, 44);
            btnDecompress.TabIndex = 13;
            btnDecompress.Text = "Decompress";
            btnDecompress.Click += btnDecompress_Click;
            // 
            // btnSave
            // 
            btnSave.Enabled = false;
            btnSave.Location = new Point(0, 535);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(248, 44);
            btnSave.TabIndex = 20;
            btnSave.Text = "Save Compressed File";
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            btnCancel.Enabled = false;
            btnCancel.Location = new Point(0, 435);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(248, 44);
            btnCancel.TabIndex = 18;
            btnCancel.Text = "Cancel";
            btnCancel.BackColor = Color.IndianRed;
            btnCancel.ForeColor = Color.White;
            btnCancel.Click += btnCancel_Click;

            //
            //btnReset
            btnReset.Location = new Point(0, 485);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(248, 44);
            btnReset.TabIndex = 19;
            btnReset.Text = "Reset";
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderSize = 0;
            btnReset.BackColor = Color.SteelBlue;
            btnReset.ForeColor = Color.White;
            btnReset.Click += btnReset_Click;
            btnReset.MouseEnter += (s, ev) => { btnReset.BackColor = Color.RoyalBlue; };
            btnReset.MouseLeave += (s, ev) => { btnReset.BackColor = Color.SteelBlue; };
            //
            // btnPlay
            // 
            btnPlay.Location = new Point(8, 21);
            btnPlay.Margin = new Padding(4);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(248, 44);
            btnPlay.TabIndex = 4;
            btnPlay.Text = "Play";
            btnPlay.Click += btnPlay_Click;
            // 

            // btnStop
            // 
            btnStop.Location = new Point(8, 72);
            btnStop.Margin = new Padding(4);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(248, 44);
            btnStop.TabIndex = 5;
            btnStop.Text = "Stop";
            btnStop.Click += btnStop_Click;
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(346, 7);
            btnBrowse.Margin = new Padding(4);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(125, 38);
            btnBrowse.TabIndex = 13;
            btnBrowse.Text = "Browse...";
            btnBrowse.Click += btnBrowse_Click;
            // 
            // lblFilePath
            // 
            lblFilePath.AutoEllipsis = true;
            lblFilePath.Location = new Point(490, 16);
            lblFilePath.Margin = new Padding(4, 0, 4, 0);
            lblFilePath.Name = "lblFilePath";
            lblFilePath.Size = new Size(562, 25);
            lblFilePath.TabIndex = 14;
            lblFilePath.Text = "No file selected";
            // 
            // pnlDropArea
            // 
            pnlDropArea.AllowDrop = true;
            pnlDropArea.BackColor = Color.WhiteSmoke;
            pnlDropArea.BorderStyle = BorderStyle.FixedSingle;
            pnlDropArea.Controls.Add(lblDropHint);
            pnlDropArea.Location = new Point(346, 63);
            pnlDropArea.Margin = new Padding(4);
            pnlDropArea.Name = "pnlDropArea";
            pnlDropArea.Size = new Size(706, 112);
            pnlDropArea.TabIndex = 15;
            // 
            // lblDropHint
            // 
            lblDropHint.AllowDrop = true;
            lblDropHint.Dock = DockStyle.Fill;
            lblDropHint.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblDropHint.ForeColor = Color.Gray;
            lblDropHint.Location = new Point(0, 0);
            lblDropHint.Margin = new Padding(4, 0, 4, 0);
            lblDropHint.Name = "lblDropHint";
            lblDropHint.Size = new Size(704, 110);
            lblDropHint.TabIndex = 0;
            lblDropHint.Text = "Drag & Drop an audio file here";
            lblDropHint.TextAlign = ContentAlignment.MiddleCenter;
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
            grpProperties.Location = new Point(346, 213);
            grpProperties.Margin = new Padding(4);
            grpProperties.Name = "grpProperties";
            grpProperties.Padding = new Padding(4);
            grpProperties.Size = new Size(706, 225);
            grpProperties.TabIndex = 16;
            grpProperties.TabStop = false;
            grpProperties.Text = "File Properties";
            // 
            // lblFileSizeTitle
            // 
            lblFileSizeTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFileSizeTitle.Location = new Point(25, 38);
            lblFileSizeTitle.Margin = new Padding(4, 0, 4, 0);
            lblFileSizeTitle.Name = "lblFileSizeTitle";
            lblFileSizeTitle.Size = new Size(138, 25);
            lblFileSizeTitle.TabIndex = 0;
            lblFileSizeTitle.Text = "File Size:";
            // 
            // lblDurationTitle
            // 
            lblDurationTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDurationTitle.Location = new Point(25, 69);
            lblDurationTitle.Margin = new Padding(4, 0, 4, 0);
            lblDurationTitle.Name = "lblDurationTitle";
            lblDurationTitle.Size = new Size(138, 25);
            lblDurationTitle.TabIndex = 1;
            lblDurationTitle.Text = "Duration:";
            // 
            // lblSampleRateTitle
            // 
            lblSampleRateTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSampleRateTitle.Location = new Point(25, 100);
            lblSampleRateTitle.Margin = new Padding(4, 0, 4, 0);
            lblSampleRateTitle.Name = "lblSampleRateTitle";
            lblSampleRateTitle.Size = new Size(138, 25);
            lblSampleRateTitle.TabIndex = 2;
            lblSampleRateTitle.Text = "Sample Rate:";
            // 
            // lblChannelsTitle
            // 
            lblChannelsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblChannelsTitle.Location = new Point(25, 131);
            lblChannelsTitle.Margin = new Padding(4, 0, 4, 0);
            lblChannelsTitle.Name = "lblChannelsTitle";
            lblChannelsTitle.Size = new Size(138, 25);
            lblChannelsTitle.TabIndex = 3;
            lblChannelsTitle.Text = "Channels:";
            // 
            // lblBitRateTitle
            // 
            lblBitRateTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBitRateTitle.Location = new Point(25, 162);
            lblBitRateTitle.Margin = new Padding(4, 0, 4, 0);
            lblBitRateTitle.Name = "lblBitRateTitle";
            lblBitRateTitle.Size = new Size(138, 25);
            lblBitRateTitle.TabIndex = 4;
            lblBitRateTitle.Text = "Bit Rate:";
            // 
            // lblEncodingTitle
            // 
            lblEncodingTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEncodingTitle.Location = new Point(25, 194);
            lblEncodingTitle.Margin = new Padding(4, 0, 4, 0);
            lblEncodingTitle.Name = "lblEncodingTitle";
            lblEncodingTitle.Size = new Size(138, 25);
            lblEncodingTitle.TabIndex = 5;
            lblEncodingTitle.Text = "Encoding:";
            // 
            // lblFileSize
            // 
            lblFileSize.Location = new Point(175, 38);
            lblFileSize.Margin = new Padding(4, 0, 4, 0);
            lblFileSize.Name = "lblFileSize";
            lblFileSize.Size = new Size(500, 25);
            lblFileSize.TabIndex = 6;
            lblFileSize.Text = "-";
            // 
            // lblDuration
            // 
            lblDuration.Location = new Point(175, 69);
            lblDuration.Margin = new Padding(4, 0, 4, 0);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(500, 25);
            lblDuration.TabIndex = 7;
            lblDuration.Text = "-";
            // 
            // lblSampleRate
            // 
            lblSampleRate.Location = new Point(175, 100);
            lblSampleRate.Margin = new Padding(4, 0, 4, 0);
            lblSampleRate.Name = "lblSampleRate";
            lblSampleRate.Size = new Size(500, 25);
            lblSampleRate.TabIndex = 8;
            lblSampleRate.Text = "-";
            // 
            // lblChannels
            // 
            lblChannels.Location = new Point(175, 131);
            lblChannels.Margin = new Padding(4, 0, 4, 0);
            lblChannels.Name = "lblChannels";
            lblChannels.Size = new Size(500, 25);
            lblChannels.TabIndex = 9;
            lblChannels.Text = "-";
            // 
            // lblBitRate
            // 
            lblBitRate.Location = new Point(175, 162);
            lblBitRate.Margin = new Padding(4, 0, 4, 0);
            lblBitRate.Name = "lblBitRate";
            lblBitRate.Size = new Size(500, 25);
            lblBitRate.TabIndex = 10;
            lblBitRate.Text = "-";
            // 
            // lblEncoding
            // 
            lblEncoding.Location = new Point(175, 194);
            lblEncoding.Margin = new Padding(4, 0, 4, 0);
            lblEncoding.Name = "lblEncoding";
            lblEncoding.Size = new Size(500, 25);
            lblEncoding.TabIndex = 11;
            lblEncoding.Text = "-";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(chartSpeed);
            tabPage2.Controls.Add(chartCompression);
            tabPage2.Controls.Add(pbCompression);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1084, 495);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Performance monitoring";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(10, 106);
            label3.Name = "label3";
            label3.Size = new Size(121, 28);
            label3.TabIndex = 3;
            label3.Text = "Progress bar";
            // 
            // chartSpeed
            // 
            chartSpeed.BackColor = Color.Gray;
            chartArea3.AxisX.MajorGrid.Enabled = false;
            chartArea3.AxisY.MajorGrid.Enabled = false;
            chartArea3.Name = "ChartArea1";
            chartSpeed.ChartAreas.Add(chartArea3);
            chartSpeed.Location = new Point(164, 29);
            chartSpeed.Name = "chartSpeed";
            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series3.Name = "Series1";
            chartSpeed.Series.Add(series3);
            chartSpeed.Size = new Size(450, 450);
            chartSpeed.TabIndex = 2;
            chartSpeed.Text = "chart2";
            title3.Name = "Title1";
            title3.Text = "Processing Speed";
            chartSpeed.Titles.Add(title3);
            chartSpeed.Click += chartSpeed_Click;
            // 
            // chartCompression
            // 
            chartCompression.BackColor = Color.Gray;
            chartArea4.AxisX.MajorGrid.Enabled = false;
            chartArea4.AxisY.MajorGrid.Enabled = false;
            chartArea4.Name = "ChartArea1";
            chartCompression.ChartAreas.Add(chartArea4);
            legend2.Name = "Legend1";
            chartCompression.Legends.Add(legend2);
            chartCompression.Location = new Point(620, 29);
            chartCompression.Name = "chartCompression";
            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            chartCompression.Series.Add(series4);
            chartCompression.Size = new Size(450, 450);
            chartCompression.TabIndex = 1;
            chartCompression.Text = "chart1";
            title4.Name = "Title1";
            title4.Text = "Compression Ratio during execution";
            chartCompression.Titles.Add(title4);
            chartCompression.Click += chartCompression_Click;
            // 
            // pbCompression
            // 
            pbCompression.BackColor = Color.DimGray;
            pbCompression.Location = new Point(10, 150);
            pbCompression.Name = "pbCompression";
            pbCompression.Size = new Size(136, 28);
            pbCompression.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 670);
            Controls.Add(tabControl1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Audio File Preview";
            FormClosing += Form1_FormClosing;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            NumQuantizationStep.ResumeLayout(false);
            NumQuantizationStep.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            pnlDropArea.ResumeLayout(false);
            grpProperties.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartSpeed).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartCompression).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox NumQuantizationStep;
        private NumericUpDown numericUpDown1;
        private Label label1;
        private Label label2;
        private ComboBox comSamplingRate;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private ProgressBar pbCompression;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSpeed;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCompression;
        private Label label3;
    }
}
