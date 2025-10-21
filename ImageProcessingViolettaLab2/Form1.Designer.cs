namespace ImageProcessingViolettaLab2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            btnOpen = new Button();
            btnConvert = new Button();
            btnSave = new Button();
            btnStandardWeights = new Button();
            pbOriginal = new PictureBox();
            pbGrayscale = new PictureBox();
            lblOriginal = new Label();
            lblGrayscale = new Label();
            groupBoxWeights = new GroupBox();
            lblBlueValue = new Label();
            lblGreenValue = new Label();
            lblRedValue = new Label();
            lblBlueWeight = new Label();
            lblGreenWeight = new Label();
            lblRedWeight = new Label();
            trackBarBlue = new TrackBar();
            trackBarGreen = new TrackBar();
            trackBarRed = new TrackBar();
            ((System.ComponentModel.ISupportInitialize)pbOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbGrayscale).BeginInit();
            groupBoxWeights.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarBlue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarGreen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarRed).BeginInit();
            SuspendLayout();
            // 
            // btnOpen
            // 
            btnOpen.Font = new Font("Segoe UI", 10F);
            btnOpen.Location = new Point(56, 1434);
            btnOpen.Margin = new Padding(6, 7, 6, 7);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(281, 104);
            btnOpen.TabIndex = 0;
            btnOpen.Text = "Відкрити";
            btnOpen.UseVisualStyleBackColor = true;
            btnOpen.Click += BtnOpenClicked;
            // 
            // btnConvert
            // 
            btnConvert.Enabled = false;
            btnConvert.Font = new Font("Segoe UI", 10F);
            btnConvert.Location = new Point(375, 1434);
            btnConvert.Margin = new Padding(6, 7, 6, 7);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(281, 104);
            btnConvert.TabIndex = 1;
            btnConvert.Text = "Перетворити";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += BtnConvertClicked;
            // 
            // btnSave
            // 
            btnSave.Enabled = false;
            btnSave.Font = new Font("Segoe UI", 10F);
            btnSave.Location = new Point(1069, 1434);
            btnSave.Margin = new Padding(6, 7, 6, 7);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(281, 104);
            btnSave.TabIndex = 3;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += BtnSaveClicked;
            // 
            // btnStandardWeights
            // 
            btnStandardWeights.Font = new Font("Segoe UI", 9F);
            btnStandardWeights.Location = new Point(694, 1434);
            btnStandardWeights.Margin = new Padding(6, 7, 6, 7);
            btnStandardWeights.Name = "btnStandardWeights";
            btnStandardWeights.Size = new Size(338, 104);
            btnStandardWeights.TabIndex = 2;
            btnStandardWeights.Text = "Стандартні ваги";
            btnStandardWeights.UseVisualStyleBackColor = true;
            btnStandardWeights.Click += BtnStandardWeightsClicked;
            // 
            // pbOriginal
            // 
            pbOriginal.BorderStyle = BorderStyle.FixedSingle;
            pbOriginal.Location = new Point(56, 139);
            pbOriginal.Margin = new Padding(6, 7, 6, 7);
            pbOriginal.Name = "pbOriginal";
            pbOriginal.Size = new Size(654, 645);
            pbOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            pbOriginal.TabIndex = 4;
            pbOriginal.TabStop = false;
            // 
            // pbGrayscale
            // 
            pbGrayscale.BorderStyle = BorderStyle.FixedSingle;
            pbGrayscale.Location = new Point(750, 139);
            pbGrayscale.Margin = new Padding(6, 7, 6, 7);
            pbGrayscale.Name = "pbGrayscale";
            pbGrayscale.Size = new Size(654, 645);
            pbGrayscale.SizeMode = PictureBoxSizeMode.Zoom;
            pbGrayscale.TabIndex = 5;
            pbGrayscale.TabStop = false;
            // 
            // lblOriginal
            // 
            lblOriginal.AutoSize = true;
            lblOriginal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOriginal.Location = new Point(56, 69);
            lblOriginal.Margin = new Padding(6, 0, 6, 0);
            lblOriginal.Name = "lblOriginal";
            lblOriginal.Size = new Size(339, 41);
            lblOriginal.TabIndex = 6;
            lblOriginal.Text = "Оригінал зображення";
            // 
            // lblGrayscale
            // 
            lblGrayscale.AutoSize = true;
            lblGrayscale.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGrayscale.Location = new Point(750, 69);
            lblGrayscale.Margin = new Padding(6, 0, 6, 0);
            lblGrayscale.Name = "lblGrayscale";
            lblGrayscale.Size = new Size(389, 41);
            lblGrayscale.TabIndex = 7;
            lblGrayscale.Text = "Напівтонове зображення";
            // 
            // groupBoxWeights
            // 
            groupBoxWeights.Controls.Add(lblBlueValue);
            groupBoxWeights.Controls.Add(lblGreenValue);
            groupBoxWeights.Controls.Add(lblRedValue);
            groupBoxWeights.Controls.Add(lblBlueWeight);
            groupBoxWeights.Controls.Add(lblGreenWeight);
            groupBoxWeights.Controls.Add(lblRedWeight);
            groupBoxWeights.Controls.Add(trackBarBlue);
            groupBoxWeights.Controls.Add(trackBarGreen);
            groupBoxWeights.Controls.Add(trackBarRed);
            groupBoxWeights.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            groupBoxWeights.Location = new Point(56, 832);
            groupBoxWeights.Margin = new Padding(6, 7, 6, 7);
            groupBoxWeights.Name = "groupBoxWeights";
            groupBoxWeights.Padding = new Padding(6, 7, 6, 7);
            groupBoxWeights.Size = new Size(1350, 555);
            groupBoxWeights.TabIndex = 8;
            groupBoxWeights.TabStop = false;
            groupBoxWeights.Text = "Ваги для перетворення (KR, KG, KB)";
            // 
            // lblBlueValue
            // 
            lblBlueValue.AutoSize = true;
            lblBlueValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBlueValue.ForeColor = Color.Blue;
            lblBlueValue.Location = new Point(1162, 416);
            lblBlueValue.Margin = new Padding(6, 0, 6, 0);
            lblBlueValue.Name = "lblBlueValue";
            lblBlueValue.Size = new Size(49, 37);
            lblBlueValue.TabIndex = 8;
            lblBlueValue.Text = "29";
            // 
            // lblGreenValue
            // 
            lblGreenValue.AutoSize = true;
            lblGreenValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGreenValue.ForeColor = Color.Green;
            lblGreenValue.Location = new Point(1162, 278);
            lblGreenValue.Margin = new Padding(6, 0, 6, 0);
            lblGreenValue.Name = "lblGreenValue";
            lblGreenValue.Size = new Size(65, 37);
            lblGreenValue.TabIndex = 7;
            lblGreenValue.Text = "150";
            // 
            // lblRedValue
            // 
            lblRedValue.AutoSize = true;
            lblRedValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRedValue.ForeColor = Color.Red;
            lblRedValue.Location = new Point(1162, 139);
            lblRedValue.Margin = new Padding(6, 0, 6, 0);
            lblRedValue.Name = "lblRedValue";
            lblRedValue.Size = new Size(49, 37);
            lblRedValue.TabIndex = 6;
            lblRedValue.Text = "77";
            // 
            // lblBlueWeight
            // 
            lblBlueWeight.AutoSize = true;
            lblBlueWeight.Font = new Font("Segoe UI", 9F);
            lblBlueWeight.Location = new Point(38, 416);
            lblBlueWeight.Margin = new Padding(6, 0, 6, 0);
            lblBlueWeight.Name = "lblBlueWeight";
            lblBlueWeight.Size = new Size(38, 37);
            lblBlueWeight.TabIndex = 5;
            lblBlueWeight.Text = "B:";
            // 
            // lblGreenWeight
            // 
            lblGreenWeight.AutoSize = true;
            lblGreenWeight.Font = new Font("Segoe UI", 9F);
            lblGreenWeight.Location = new Point(38, 278);
            lblGreenWeight.Margin = new Padding(6, 0, 6, 0);
            lblGreenWeight.Name = "lblGreenWeight";
            lblGreenWeight.Size = new Size(42, 37);
            lblGreenWeight.TabIndex = 4;
            lblGreenWeight.Text = "G:";
            // 
            // lblRedWeight
            // 
            lblRedWeight.AutoSize = true;
            lblRedWeight.Font = new Font("Segoe UI", 9F);
            lblRedWeight.Location = new Point(38, 139);
            lblRedWeight.Margin = new Padding(6, 0, 6, 0);
            lblRedWeight.Name = "lblRedWeight";
            lblRedWeight.Size = new Size(39, 37);
            lblRedWeight.TabIndex = 3;
            lblRedWeight.Text = "R:";
            // 
            // trackBarBlue
            // 
            trackBarBlue.Location = new Point(281, 393);
            trackBarBlue.Margin = new Padding(6, 7, 6, 7);
            trackBarBlue.Maximum = 255;
            trackBarBlue.Name = "trackBarBlue";
            trackBarBlue.Size = new Size(844, 101);
            trackBarBlue.TabIndex = 2;
            trackBarBlue.TickFrequency = 25;
            trackBarBlue.Value = 29;
            trackBarBlue.Scroll += TrackBarBlue_Scroll;
            // 
            // trackBarGreen
            // 
            trackBarGreen.Location = new Point(281, 254);
            trackBarGreen.Margin = new Padding(6, 7, 6, 7);
            trackBarGreen.Maximum = 255;
            trackBarGreen.Name = "trackBarGreen";
            trackBarGreen.Size = new Size(844, 101);
            trackBarGreen.TabIndex = 1;
            trackBarGreen.TickFrequency = 25;
            trackBarGreen.Value = 150;
            trackBarGreen.Scroll += TrackBarGreen_Scroll;
            // 
            // trackBarRed
            // 
            trackBarRed.Location = new Point(281, 116);
            trackBarRed.Margin = new Padding(6, 7, 6, 7);
            trackBarRed.Maximum = 255;
            trackBarRed.Name = "trackBarRed";
            trackBarRed.Size = new Size(844, 101);
            trackBarRed.TabIndex = 0;
            trackBarRed.TickFrequency = 25;
            trackBarRed.Value = 77;
            trackBarRed.Scroll += TrackBarRed_Scroll;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1462, 1596);
            Controls.Add(groupBoxWeights);
            Controls.Add(lblGrayscale);
            Controls.Add(lblOriginal);
            Controls.Add(pbGrayscale);
            Controls.Add(pbOriginal);
            Controls.Add(btnSave);
            Controls.Add(btnStandardWeights);
            Controls.Add(btnConvert);
            Controls.Add(btnOpen);
            Margin = new Padding(6, 7, 6, 7);
            Name = "Form1";
            Text = "Лабороторна 2";
            ((System.ComponentModel.ISupportInitialize)pbOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbGrayscale).EndInit();
            groupBoxWeights.ResumeLayout(false);
            groupBoxWeights.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBarBlue).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarGreen).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarRed).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnStandardWeights;
        private System.Windows.Forms.PictureBox pbOriginal;
        private System.Windows.Forms.PictureBox pbGrayscale;
        private System.Windows.Forms.Label lblOriginal;
        private System.Windows.Forms.Label lblGrayscale;
        private System.Windows.Forms.GroupBox groupBoxWeights;
        private System.Windows.Forms.TrackBar trackBarRed;
        private System.Windows.Forms.TrackBar trackBarGreen;
        private System.Windows.Forms.TrackBar trackBarBlue;
        private System.Windows.Forms.Label lblRedWeight;
        private System.Windows.Forms.Label lblGreenWeight;
        private System.Windows.Forms.Label lblBlueWeight;
        private System.Windows.Forms.Label lblRedValue;
        private System.Windows.Forms.Label lblGreenValue;
        private System.Windows.Forms.Label lblBlueValue;
    }
}