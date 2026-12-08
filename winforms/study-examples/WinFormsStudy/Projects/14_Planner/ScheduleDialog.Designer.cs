namespace WinFormsStudy.Projects
{
    partial class ScheduleDialog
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
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblWhen = new Label();
            dtpDate = new DateTimePicker();
            dtpTime = new DateTimePicker();
            lblRemind = new Label();
            cboRemind = new ComboBox();
            lblMemo = new Label();
            txtMemo = new TextBox();
            btnOk = new Button();
            btnCancel = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(37, 19);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "제목";
            //
            // txtTitle
            //
            txtTitle.Location = new Point(90, 19);
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "예: 팀 회의";
            txtTitle.Size = new Size(290, 25);
            txtTitle.TabIndex = 1;
            //
            // lblWhen
            //
            lblWhen.AutoSize = true;
            lblWhen.Location = new Point(20, 62);
            lblWhen.Name = "lblWhen";
            lblWhen.Size = new Size(37, 19);
            lblWhen.TabIndex = 2;
            lblWhen.Text = "언제";
            //
            // dtpDate
            //
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(90, 59);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(160, 25);
            dtpDate.TabIndex = 3;
            //
            // dtpTime
            //
            dtpTime.CustomFormat = "HH:mm";
            dtpTime.Format = DateTimePickerFormat.Custom;
            dtpTime.Location = new Point(260, 59);
            dtpTime.Name = "dtpTime";
            dtpTime.ShowUpDown = true;
            dtpTime.Size = new Size(120, 25);
            dtpTime.TabIndex = 4;
            //
            // lblRemind
            //
            lblRemind.AutoSize = true;
            lblRemind.Location = new Point(20, 102);
            lblRemind.Name = "lblRemind";
            lblRemind.Size = new Size(37, 19);
            lblRemind.TabIndex = 5;
            lblRemind.Text = "알림";
            //
            // cboRemind
            //
            cboRemind.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRemind.Location = new Point(90, 99);
            cboRemind.Name = "cboRemind";
            cboRemind.Size = new Size(160, 25);
            cboRemind.TabIndex = 6;
            //
            // lblMemo
            //
            lblMemo.AutoSize = true;
            lblMemo.Location = new Point(20, 142);
            lblMemo.Name = "lblMemo";
            lblMemo.Size = new Size(37, 19);
            lblMemo.TabIndex = 7;
            lblMemo.Text = "메모";
            //
            // txtMemo
            //
            txtMemo.Location = new Point(90, 139);
            txtMemo.Multiline = true;
            txtMemo.Name = "txtMemo";
            txtMemo.ScrollBars = ScrollBars.Vertical;
            txtMemo.Size = new Size(290, 80);
            txtMemo.TabIndex = 8;
            //
            // btnOk
            //
            btnOk.Location = new Point(170, 236);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 34);
            btnOk.TabIndex = 9;
            btnOk.Text = "저장";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(280, 236);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 34);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // errorProvider1
            //
            errorProvider1.ContainerControl = this;
            //
            // ScheduleDialog
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnCancel;
            ClientSize = new Size(404, 288);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(txtMemo);
            Controls.Add(lblMemo);
            Controls.Add(cboRemind);
            Controls.Add(lblRemind);
            Controls.Add(dtpTime);
            Controls.Add(dtpDate);
            Controls.Add(lblWhen);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ScheduleDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "일정 추가";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblWhen;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpTime;
        private Label lblRemind;
        private ComboBox cboRemind;
        private Label lblMemo;
        private TextBox txtMemo;
        private Button btnOk;
        private Button btnCancel;
        private ErrorProvider errorProvider1;
    }
}
