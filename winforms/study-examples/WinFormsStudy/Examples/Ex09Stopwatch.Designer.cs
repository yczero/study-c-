namespace WinFormsStudy.Examples
{
    partial class Ex09Stopwatch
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
            components = new System.ComponentModel.Container();
            lblTime = new Label();
            btnStart = new Button();
            btnLap = new Button();
            btnReset = new Button();
            lstLaps = new ListBox();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            //
            // lblTime
            //
            lblTime.BackColor = Color.FromArgb(30, 34, 44);
            lblTime.Font = new Font("Consolas", 36F, FontStyle.Bold);
            lblTime.ForeColor = Color.White;
            lblTime.Location = new Point(12, 12);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(372, 90);
            lblTime.TabIndex = 0;
            lblTime.Text = "00:00.00";
            lblTime.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnStart
            //
            btnStart.BackColor = Color.PaleGreen;
            btnStart.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            btnStart.Location = new Point(12, 112);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(120, 42);
            btnStart.TabIndex = 1;
            btnStart.Text = "시작";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            //
            // btnLap
            //
            btnLap.Enabled = false;
            btnLap.Font = new Font("맑은 고딕", 11F);
            btnLap.Location = new Point(138, 112);
            btnLap.Name = "btnLap";
            btnLap.Size = new Size(120, 42);
            btnLap.TabIndex = 2;
            btnLap.Text = "랩";
            btnLap.UseVisualStyleBackColor = true;
            btnLap.Click += btnLap_Click;
            //
            // btnReset
            //
            btnReset.Font = new Font("맑은 고딕", 11F);
            btnReset.Location = new Point(264, 112);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(120, 42);
            btnReset.TabIndex = 3;
            btnReset.Text = "초기화";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            //
            // lstLaps
            //
            lstLaps.Font = new Font("Consolas", 11F);
            lstLaps.FormattingEnabled = true;
            lstLaps.ItemHeight = 18;
            lstLaps.Location = new Point(12, 166);
            lstLaps.Name = "lstLaps";
            lstLaps.Size = new Size(372, 220);
            lstLaps.TabIndex = 4;
            //
            // timer1
            //
            timer1.Interval = 30;
            timer1.Tick += timer1_Tick;
            //
            // Ex09Stopwatch
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(396, 400);
            Controls.Add(lstLaps);
            Controls.Add(btnReset);
            Controls.Add(btnLap);
            Controls.Add(btnStart);
            Controls.Add(lblTime);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Ex09Stopwatch";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "09 스톱워치 (Timer)";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTime;
        private Button btnStart;
        private Button btnLap;
        private Button btnReset;
        private ListBox lstLaps;
        private System.Windows.Forms.Timer timer1;
    }
}
