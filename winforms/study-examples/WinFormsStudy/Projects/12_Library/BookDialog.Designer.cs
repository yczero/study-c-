namespace WinFormsStudy.Projects
{
    partial class BookDialog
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
            lblAuthor = new Label();
            txtAuthor = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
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
            txtTitle.Size = new Size(260, 25);
            txtTitle.TabIndex = 1;
            //
            // lblAuthor
            //
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(20, 62);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(37, 19);
            lblAuthor.TabIndex = 2;
            lblAuthor.Text = "저자";
            //
            // txtAuthor
            //
            txtAuthor.Location = new Point(90, 59);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(260, 25);
            txtAuthor.TabIndex = 3;
            //
            // lblCategory
            //
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(20, 102);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(37, 19);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "분류";
            //
            // cboCategory
            //
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(90, 99);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(140, 25);
            cboCategory.TabIndex = 5;
            //
            // btnOk
            //
            btnOk.Location = new Point(150, 146);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 34);
            btnOk.TabIndex = 6;
            btnOk.Text = "등록";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(260, 146);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 34);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // errorProvider1
            //
            errorProvider1.ContainerControl = this;
            //
            // BookDialog
            //
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnCancel;
            ClientSize = new Size(384, 198);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(cboCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtAuthor);
            Controls.Add(lblAuthor);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BookDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "책 등록";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblAuthor;
        private TextBox txtAuthor;
        private Label lblCategory;
        private ComboBox cboCategory;
        private Button btnOk;
        private Button btnCancel;
        private ErrorProvider errorProvider1;
    }
}
