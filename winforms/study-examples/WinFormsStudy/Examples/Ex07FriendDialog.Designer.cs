namespace WinFormsStudy.Examples
{
    partial class Ex07FriendDialog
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
            lblName = new Label();
            txtName = new TextBox();
            lblAge = new Label();
            nudAge = new NumericUpDown();
            lblMemo = new Label();
            txtMemo = new TextBox();
            btnOk = new Button();
            btnCancel = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)nudAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Location = new Point(16, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(37, 19);
            lblName.TabIndex = 0;
            lblName.Text = "이름";
            //
            // txtName
            //
            txtName.Location = new Point(80, 17);
            txtName.Name = "txtName";
            txtName.Size = new Size(220, 25);
            txtName.TabIndex = 1;
            //
            // lblAge
            //
            lblAge.AutoSize = true;
            lblAge.Location = new Point(16, 56);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(37, 19);
            lblAge.TabIndex = 2;
            lblAge.Text = "나이";
            //
            // nudAge
            //
            nudAge.Location = new Point(80, 53);
            nudAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            nudAge.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAge.Name = "nudAge";
            nudAge.Size = new Size(90, 25);
            nudAge.TabIndex = 3;
            nudAge.Value = new decimal(new int[] { 20, 0, 0, 0 });
            //
            // lblMemo
            //
            lblMemo.AutoSize = true;
            lblMemo.Location = new Point(16, 92);
            lblMemo.Name = "lblMemo";
            lblMemo.Size = new Size(37, 19);
            lblMemo.TabIndex = 4;
            lblMemo.Text = "메모";
            //
            // txtMemo
            //
            txtMemo.Location = new Point(80, 89);
            txtMemo.Name = "txtMemo";
            txtMemo.PlaceholderText = "예: 고등학교 친구";
            txtMemo.Size = new Size(220, 25);
            txtMemo.TabIndex = 5;
            //
            // btnOk
            //
            btnOk.Location = new Point(124, 136);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(85, 32);
            btnOk.TabIndex = 6;
            btnOk.Text = "확인";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(215, 136);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 32);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // errorProvider1
            //
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.ContainerControl = this;
            //
            // Ex07FriendDialog
            //
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnCancel;
            ClientSize = new Size(330, 184);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(txtMemo);
            Controls.Add(lblMemo);
            Controls.Add(nudAge);
            Controls.Add(lblAge);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Ex07FriendDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "친구 추가";
            ((System.ComponentModel.ISupportInitialize)nudAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Label lblAge;
        private NumericUpDown nudAge;
        private Label lblMemo;
        private TextBox txtMemo;
        private Button btnOk;
        private Button btnCancel;
        private ErrorProvider errorProvider1;
    }
}
