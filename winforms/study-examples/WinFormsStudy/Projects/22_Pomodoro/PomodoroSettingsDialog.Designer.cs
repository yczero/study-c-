namespace WinFormsStudy.Projects
{
    partial class PomodoroSettingsDialog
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
            lblFocus = new Label();
            nudFocus = new NumericUpDown();
            lblFocusUnit = new Label();
            lblShort = new Label();
            nudShort = new NumericUpDown();
            lblShortUnit = new Label();
            lblLong = new Label();
            nudLong = new NumericUpDown();
            lblLongUnit = new Label();
            lblEvery = new Label();
            nudEvery = new NumericUpDown();
            lblEveryUnit = new Label();
            chkAutoStart = new CheckBox();
            chkSound = new CheckBox();
            chkTray = new CheckBox();
            btnDefault = new Button();
            btnOk = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)nudFocus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudShort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudLong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudEvery).BeginInit();
            SuspendLayout();
            //
            // lblFocus
            //
            lblFocus.AutoSize = true;
            lblFocus.Location = new Point(20, 24);
            lblFocus.Name = "lblFocus";
            lblFocus.Size = new Size(80, 19);
            lblFocus.TabIndex = 0;
            lblFocus.Text = "집중";
            //
            // nudFocus
            //
            nudFocus.Location = new Point(150, 22);
            nudFocus.Maximum = new decimal(new int[] { 90, 0, 0, 0 });
            nudFocus.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudFocus.Name = "nudFocus";
            nudFocus.Size = new Size(70, 25);
            nudFocus.TabIndex = 1;
            nudFocus.TextAlign = HorizontalAlignment.Right;
            nudFocus.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblFocusUnit
            //
            lblFocusUnit.AutoSize = true;
            lblFocusUnit.Location = new Point(226, 24);
            lblFocusUnit.Name = "lblFocusUnit";
            lblFocusUnit.Size = new Size(50, 19);
            lblFocusUnit.TabIndex = 2;
            lblFocusUnit.Text = "분";
            //
            // lblShort
            //
            lblShort.AutoSize = true;
            lblShort.Location = new Point(20, 60);
            lblShort.Name = "lblShort";
            lblShort.Size = new Size(80, 19);
            lblShort.TabIndex = 3;
            lblShort.Text = "짧은 휴식";
            //
            // nudShort
            //
            nudShort.Location = new Point(150, 58);
            nudShort.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            nudShort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudShort.Name = "nudShort";
            nudShort.Size = new Size(70, 25);
            nudShort.TabIndex = 4;
            nudShort.TextAlign = HorizontalAlignment.Right;
            nudShort.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblShortUnit
            //
            lblShortUnit.AutoSize = true;
            lblShortUnit.Location = new Point(226, 60);
            lblShortUnit.Name = "lblShortUnit";
            lblShortUnit.Size = new Size(50, 19);
            lblShortUnit.TabIndex = 5;
            lblShortUnit.Text = "분";
            //
            // lblLong
            //
            lblLong.AutoSize = true;
            lblLong.Location = new Point(20, 96);
            lblLong.Name = "lblLong";
            lblLong.Size = new Size(80, 19);
            lblLong.TabIndex = 6;
            lblLong.Text = "긴 휴식";
            //
            // nudLong
            //
            nudLong.Location = new Point(150, 94);
            nudLong.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            nudLong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudLong.Name = "nudLong";
            nudLong.Size = new Size(70, 25);
            nudLong.TabIndex = 7;
            nudLong.TextAlign = HorizontalAlignment.Right;
            nudLong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblLongUnit
            //
            lblLongUnit.AutoSize = true;
            lblLongUnit.Location = new Point(226, 96);
            lblLongUnit.Name = "lblLongUnit";
            lblLongUnit.Size = new Size(50, 19);
            lblLongUnit.TabIndex = 8;
            lblLongUnit.Text = "분";
            //
            // lblEvery
            //
            lblEvery.AutoSize = true;
            lblEvery.Location = new Point(20, 132);
            lblEvery.Name = "lblEvery";
            lblEvery.Size = new Size(80, 19);
            lblEvery.TabIndex = 9;
            lblEvery.Text = "긴 휴식 간격";
            //
            // nudEvery
            //
            nudEvery.Location = new Point(150, 130);
            nudEvery.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            nudEvery.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            nudEvery.Name = "nudEvery";
            nudEvery.Size = new Size(70, 25);
            nudEvery.TabIndex = 10;
            nudEvery.TextAlign = HorizontalAlignment.Right;
            nudEvery.Value = new decimal(new int[] { 2, 0, 0, 0 });
            //
            // lblEveryUnit
            //
            lblEveryUnit.AutoSize = true;
            lblEveryUnit.Location = new Point(226, 132);
            lblEveryUnit.Name = "lblEveryUnit";
            lblEveryUnit.Size = new Size(50, 19);
            lblEveryUnit.TabIndex = 11;
            lblEveryUnit.Text = "번마다";
            //
            // chkAutoStart
            //
            chkAutoStart.AutoSize = true;
            chkAutoStart.Location = new Point(22, 170);
            chkAutoStart.Name = "chkAutoStart";
            chkAutoStart.Size = new Size(200, 23);
            chkAutoStart.TabIndex = 12;
            chkAutoStart.Text = "끝나면 다음 것 바로 시작";
            chkAutoStart.UseVisualStyleBackColor = true;
            //
            // chkSound
            //
            chkSound.AutoSize = true;
            chkSound.Location = new Point(22, 200);
            chkSound.Name = "chkSound";
            chkSound.Size = new Size(200, 23);
            chkSound.TabIndex = 13;
            chkSound.Text = "끝날 때 소리 내기";
            chkSound.UseVisualStyleBackColor = true;
            //
            // chkTray
            //
            chkTray.AutoSize = true;
            chkTray.Location = new Point(22, 230);
            chkTray.Name = "chkTray";
            chkTray.Size = new Size(200, 23);
            chkTray.TabIndex = 14;
            chkTray.Text = "최소화하면 트레이로 숨기기";
            chkTray.UseVisualStyleBackColor = true;
            //
            // btnDefault
            //
            btnDefault.Location = new Point(20, 276);
            btnDefault.Name = "btnDefault";
            btnDefault.Size = new Size(100, 32);
            btnDefault.TabIndex = 15;
            btnDefault.Text = "기본값";
            btnDefault.UseVisualStyleBackColor = true;
            btnDefault.Click += btnDefault_Click;
            //
            // btnOk
            //
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(140, 276);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(90, 32);
            btnOk.TabIndex = 16;
            btnOk.Text = "저장";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(236, 276);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 32);
            btnCancel.TabIndex = 17;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // PomodoroSettingsDialog
            //
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnCancel;
            ClientSize = new Size(346, 324);
            Controls.Add(lblFocus);
            Controls.Add(nudFocus);
            Controls.Add(lblFocusUnit);
            Controls.Add(lblShort);
            Controls.Add(nudShort);
            Controls.Add(lblShortUnit);
            Controls.Add(lblLong);
            Controls.Add(nudLong);
            Controls.Add(lblLongUnit);
            Controls.Add(lblEvery);
            Controls.Add(nudEvery);
            Controls.Add(lblEveryUnit);
            Controls.Add(chkAutoStart);
            Controls.Add(chkSound);
            Controls.Add(chkTray);
            Controls.Add(btnDefault);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PomodoroSettingsDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "설정";
            ((System.ComponentModel.ISupportInitialize)nudFocus).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudShort).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudLong).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudEvery).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFocus;
        private NumericUpDown nudFocus;
        private Label lblFocusUnit;
        private Label lblShort;
        private NumericUpDown nudShort;
        private Label lblShortUnit;
        private Label lblLong;
        private NumericUpDown nudLong;
        private Label lblLongUnit;
        private Label lblEvery;
        private NumericUpDown nudEvery;
        private Label lblEveryUnit;
        private CheckBox chkAutoStart;
        private CheckBox chkSound;
        private CheckBox chkTray;
        private Button btnDefault;
        private Button btnOk;
        private Button btnCancel;
    }
}
