namespace WinFormsStudy.Projects
{
    partial class BorrowDialog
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
            lblBook = new Label();
            lblMember = new Label();
            cboMember = new ComboBox();
            lblDue = new Label();
            lblDueValue = new Label();
            btnOk = new Button();
            btnCancel = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            //
            // lblBook
            //
            lblBook.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            lblBook.Location = new Point(20, 16);
            lblBook.Name = "lblBook";
            lblBook.Size = new Size(360, 26);
            lblBook.TabIndex = 0;
            lblBook.Text = "「책 제목」 저자";
            //
            // lblMember
            //
            lblMember.AutoSize = true;
            lblMember.Location = new Point(20, 62);
            lblMember.Name = "lblMember";
            lblMember.Size = new Size(70, 19);
            lblMember.TabIndex = 1;
            lblMember.Text = "회원 이름";
            //
            // cboMember
            //
            cboMember.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboMember.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboMember.Location = new Point(120, 59);
            cboMember.Name = "cboMember";
            cboMember.Size = new Size(230, 25);
            cboMember.TabIndex = 2;
            //
            // lblDue
            //
            lblDue.AutoSize = true;
            lblDue.Location = new Point(20, 102);
            lblDue.Name = "lblDue";
            lblDue.Size = new Size(84, 19);
            lblDue.TabIndex = 3;
            lblDue.Text = "반납 예정일";
            //
            // lblDueValue
            //
            lblDueValue.AutoSize = true;
            lblDueValue.ForeColor = Color.FromArgb(52, 120, 200);
            lblDueValue.Location = new Point(118, 102);
            lblDueValue.Name = "lblDueValue";
            lblDueValue.Size = new Size(150, 19);
            lblDueValue.TabIndex = 4;
            lblDueValue.Text = "2026년 1월 1일";
            //
            // btnOk
            //
            btnOk.Location = new Point(170, 144);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 34);
            btnOk.TabIndex = 5;
            btnOk.Text = "대여";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(280, 144);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 34);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // errorProvider1
            //
            errorProvider1.ContainerControl = this;
            //
            // BorrowDialog
            //
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnCancel;
            ClientSize = new Size(400, 196);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(lblDueValue);
            Controls.Add(lblDue);
            Controls.Add(cboMember);
            Controls.Add(lblMember);
            Controls.Add(lblBook);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BorrowDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "대여";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBook;
        private Label lblMember;
        private ComboBox cboMember;
        private Label lblDue;
        private Label lblDueValue;
        private Button btnOk;
        private Button btnCancel;
        private ErrorProvider errorProvider1;
    }
}
