namespace WinFormsStudy.Examples
{
    partial class Ex08Contacts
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
            dgvContacts = new DataGridView();
            colFavorite = new DataGridViewCheckBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            bindingSource1 = new BindingSource(components);
            btnDelete = new Button();
            lblStatus = new Label();
            btnSave = new Button();
            btnReload = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvContacts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            //
            // dgvContacts
            //
            dgvContacts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContacts.BackgroundColor = Color.White;
            dgvContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContacts.Columns.AddRange(new DataGridViewColumn[] { colFavorite, colName, colPhone, colEmail });
            dgvContacts.DataSource = bindingSource1;
            dgvContacts.Location = new Point(12, 12);
            dgvContacts.Name = "dgvContacts";
            dgvContacts.RowHeadersWidth = 30;
            dgvContacts.Size = new Size(616, 330);
            dgvContacts.TabIndex = 0;
            //
            // colFavorite
            //
            colFavorite.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colFavorite.DataPropertyName = "Favorite";
            colFavorite.HeaderText = "★";
            colFavorite.Name = "colFavorite";
            colFavorite.Width = 44;
            //
            // colName
            //
            colName.DataPropertyName = "Name";
            colName.FillWeight = 25F;
            colName.HeaderText = "이름";
            colName.Name = "colName";
            //
            // colPhone
            //
            colPhone.DataPropertyName = "Phone";
            colPhone.FillWeight = 30F;
            colPhone.HeaderText = "전화번호";
            colPhone.Name = "colPhone";
            //
            // colEmail
            //
            colEmail.DataPropertyName = "Email";
            colEmail.FillWeight = 45F;
            colEmail.HeaderText = "이메일";
            colEmail.Name = "colEmail";
            //
            // bindingSource1
            //
            bindingSource1.ListChanged += bindingSource1_ListChanged;
            //
            // btnDelete
            //
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDelete.Location = new Point(12, 354);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 34);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "선택 줄 삭제";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // lblStatus
            //
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Location = new Point(140, 362);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(256, 20);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "맨 아래 빈 줄에 바로 입력하세요";
            //
            // btnSave
            //
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Location = new Point(404, 354);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 34);
            btnSave.TabIndex = 3;
            btnSave.Text = "저장";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            //
            // btnReload
            //
            btnReload.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnReload.Location = new Point(510, 354);
            btnReload.Name = "btnReload";
            btnReload.Size = new Size(118, 34);
            btnReload.TabIndex = 4;
            btnReload.Text = "다시 불러오기";
            btnReload.UseVisualStyleBackColor = true;
            btnReload.Click += btnReload_Click;
            //
            // Ex08Contacts
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(640, 400);
            Controls.Add(btnReload);
            Controls.Add(btnSave);
            Controls.Add(lblStatus);
            Controls.Add(btnDelete);
            Controls.Add(dgvContacts);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(520, 300);
            Name = "Ex08Contacts";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "08 주소록 (DataGridView)";
            FormClosing += Ex08Contacts_FormClosing;
            ((System.ComponentModel.ISupportInitialize)dgvContacts).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvContacts;
        private DataGridViewCheckBoxColumn colFavorite;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colEmail;
        private BindingSource bindingSource1;
        private Button btnDelete;
        private Label lblStatus;
        private Button btnSave;
        private Button btnReload;
    }
}
