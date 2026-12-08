namespace WinFormsStudy.Examples
{
    partial class Ex04DateNumber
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
            grpDday = new GroupBox();
            lblDday = new Label();
            dtpTarget = new DateTimePicker();
            lblTarget = new Label();
            grpBmi = new GroupBox();
            lblBmi = new Label();
            pgbBmi = new ProgressBar();
            nudWeight = new NumericUpDown();
            lblWeight = new Label();
            nudHeight = new NumericUpDown();
            lblHeight = new Label();
            grpOpacity = new GroupBox();
            lblOpacity = new Label();
            trkOpacity = new TrackBar();
            grpDday.SuspendLayout();
            grpBmi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudHeight).BeginInit();
            grpOpacity.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkOpacity).BeginInit();
            SuspendLayout();
            // 
            // grpDday
            // 
            grpDday.Controls.Add(lblDday);
            grpDday.Controls.Add(dtpTarget);
            grpDday.Controls.Add(lblTarget);
            grpDday.Location = new Point(12, 12);
            grpDday.Name = "grpDday";
            grpDday.Size = new Size(460, 100);
            grpDday.TabIndex = 0;
            grpDday.TabStop = false;
            grpDday.Text = "D-day 계산 (DateTimePicker)";
            // 
            // lblDday
            // 
            lblDday.Font = new Font("맑은 고딕", 20F, FontStyle.Bold);
            lblDday.ForeColor = Color.RoyalBlue;
            lblDday.Location = new Point(260, 30);
            lblDday.Name = "lblDday";
            lblDday.Size = new Size(184, 54);
            lblDday.TabIndex = 2;
            lblDday.Text = "D-day";
            lblDday.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dtpTarget
            // 
            dtpTarget.Location = new Point(16, 56);
            dtpTarget.Name = "dtpTarget";
            dtpTarget.Size = new Size(230, 25);
            dtpTarget.TabIndex = 1;
            dtpTarget.ValueChanged += dtpTarget_ValueChanged;
            // 
            // lblTarget
            // 
            lblTarget.AutoSize = true;
            lblTarget.Location = new Point(16, 30);
            lblTarget.Name = "lblTarget";
            lblTarget.Size = new Size(70, 19);
            lblTarget.TabIndex = 0;
            lblTarget.Text = "목표 날짜";
            // 
            // grpBmi
            // 
            grpBmi.Controls.Add(lblBmi);
            grpBmi.Controls.Add(pgbBmi);
            grpBmi.Controls.Add(nudWeight);
            grpBmi.Controls.Add(lblWeight);
            grpBmi.Controls.Add(nudHeight);
            grpBmi.Controls.Add(lblHeight);
            grpBmi.Location = new Point(12, 122);
            grpBmi.Name = "grpBmi";
            grpBmi.Size = new Size(460, 150);
            grpBmi.TabIndex = 1;
            grpBmi.TabStop = false;
            grpBmi.Text = "BMI 계산 (NumericUpDown + ProgressBar)";
            // 
            // lblBmi
            // 
            lblBmi.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            lblBmi.Location = new Point(16, 106);
            lblBmi.Name = "lblBmi";
            lblBmi.Size = new Size(424, 28);
            lblBmi.TabIndex = 5;
            lblBmi.Text = "BMI";
            // 
            // pgbBmi
            // 
            pgbBmi.Location = new Point(16, 72);
            pgbBmi.Maximum = 40;
            pgbBmi.Name = "pgbBmi";
            pgbBmi.Size = new Size(424, 24);
            pgbBmi.TabIndex = 4;
            // 
            // nudWeight
            // 
            nudWeight.DecimalPlaces = 1;
            nudWeight.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            nudWeight.Location = new Point(330, 30);
            nudWeight.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nudWeight.Minimum = new decimal(new int[] { 30, 0, 0, 0 });
            nudWeight.Name = "nudWeight";
            nudWeight.Size = new Size(110, 25);
            nudWeight.TabIndex = 3;
            nudWeight.TextAlign = HorizontalAlignment.Right;
            nudWeight.Value = new decimal(new int[] { 65, 0, 0, 0 });
            nudWeight.ValueChanged += Bmi_Changed;
            // 
            // lblWeight
            // 
            lblWeight.AutoSize = true;
            lblWeight.Location = new Point(230, 32);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(79, 19);
            lblWeight.TabIndex = 2;
            lblWeight.Text = "몸무게 (kg)";
            // 
            // nudHeight
            // 
            nudHeight.DecimalPlaces = 1;
            nudHeight.Location = new Point(100, 30);
            nudHeight.Maximum = new decimal(new int[] { 230, 0, 0, 0 });
            nudHeight.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudHeight.Name = "nudHeight";
            nudHeight.Size = new Size(110, 25);
            nudHeight.TabIndex = 1;
            nudHeight.TextAlign = HorizontalAlignment.Right;
            nudHeight.Value = new decimal(new int[] { 170, 0, 0, 0 });
            nudHeight.ValueChanged += Bmi_Changed;
            // 
            // lblHeight
            // 
            lblHeight.AutoSize = true;
            lblHeight.Location = new Point(16, 32);
            lblHeight.Name = "lblHeight";
            lblHeight.Size = new Size(55, 19);
            lblHeight.TabIndex = 0;
            lblHeight.Text = "키 (cm)";
            // 
            // grpOpacity
            // 
            grpOpacity.Controls.Add(lblOpacity);
            grpOpacity.Controls.Add(trkOpacity);
            grpOpacity.Location = new Point(12, 282);
            grpOpacity.Name = "grpOpacity";
            grpOpacity.Size = new Size(460, 100);
            grpOpacity.TabIndex = 2;
            grpOpacity.TabStop = false;
            grpOpacity.Text = "창 투명도 (TrackBar)";
            // 
            // lblOpacity
            // 
            lblOpacity.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            lblOpacity.Location = new Point(356, 32);
            lblOpacity.Name = "lblOpacity";
            lblOpacity.Size = new Size(84, 28);
            lblOpacity.TabIndex = 1;
            lblOpacity.Text = "100%";
            lblOpacity.TextAlign = ContentAlignment.MiddleRight;
            // 
            // trkOpacity
            // 
            trkOpacity.LargeChange = 10;
            trkOpacity.Location = new Point(16, 30);
            trkOpacity.Maximum = 100;
            trkOpacity.Minimum = 30;
            trkOpacity.Name = "trkOpacity";
            trkOpacity.Size = new Size(330, 45);
            trkOpacity.SmallChange = 5;
            trkOpacity.TabIndex = 0;
            trkOpacity.TickFrequency = 10;
            trkOpacity.Value = 100;
            trkOpacity.Scroll += trkOpacity_Scroll;
            // 
            // Ex04DateNumber
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(498, 414);
            Controls.Add(grpOpacity);
            Controls.Add(grpBmi);
            Controls.Add(grpDday);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Ex04DateNumber";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "04 날짜 · 숫자";
            Load += Ex04DateNumber_Load;
            grpDday.ResumeLayout(false);
            grpDday.PerformLayout();
            grpBmi.ResumeLayout(false);
            grpBmi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudHeight).EndInit();
            grpOpacity.ResumeLayout(false);
            grpOpacity.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkOpacity).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpDday;
        private Label lblDday;
        private DateTimePicker dtpTarget;
        private Label lblTarget;
        private GroupBox grpBmi;
        private Label lblBmi;
        private ProgressBar pgbBmi;
        private NumericUpDown nudWeight;
        private Label lblWeight;
        private NumericUpDown nudHeight;
        private Label lblHeight;
        private GroupBox grpOpacity;
        private Label lblOpacity;
        private TrackBar trkOpacity;
    }
}
