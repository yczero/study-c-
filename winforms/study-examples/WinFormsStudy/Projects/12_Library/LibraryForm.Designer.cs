namespace WinFormsStudy.Projects
{
    partial class LibraryForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlSearch = new Panel();
            btnAddBook = new Button();
            chkAvailableOnly = new CheckBox();
            cboCategory = new ComboBox();
            txtSearch = new TextBox();
            lblSearch = new Label();
            dgvBooks = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colBorrower = new DataGridViewTextBoxColumn();
            colDue = new DataGridViewTextBoxColumn();
            bindingSource1 = new BindingSource(components);
            pnlBottom = new Panel();
            btnDeleteBook = new Button();
            btnReturn = new Button();
            btnBorrow = new Button();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblCount = new ToolStripStatusLabel();
            lblOverdue = new ToolStripStatusLabel();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            pnlBottom.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // pnlSearch
            //
            pnlSearch.BackColor = Color.FromArgb(232, 240, 250);
            pnlSearch.Controls.Add(btnAddBook);
            pnlSearch.Controls.Add(chkAvailableOnly);
            pnlSearch.Controls.Add(cboCategory);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(0, 0);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(960, 56);
            pnlSearch.TabIndex = 0;
            //
            // lblSearch
            //
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(14, 18);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(37, 19);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "검색";
            //
            // txtSearch
            //
            txtSearch.Location = new Point(58, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "제목 또는 저자";
            txtSearch.Size = new Size(260, 25);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += Filter_Changed;
            //
            // cboCategory
            //
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Location = new Point(330, 15);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(130, 25);
            cboCategory.TabIndex = 2;
            cboCategory.SelectedIndexChanged += Filter_Changed;
            //
            // chkAvailableOnly
            //
            chkAvailableOnly.AutoSize = true;
            chkAvailableOnly.Location = new Point(476, 17);
            chkAvailableOnly.Name = "chkAvailableOnly";
            chkAvailableOnly.Size = new Size(110, 23);
            chkAvailableOnly.TabIndex = 3;
            chkAvailableOnly.Text = "대여 가능만";
            chkAvailableOnly.UseVisualStyleBackColor = true;
            chkAvailableOnly.CheckedChanged += Filter_Changed;
            //
            // btnAddBook
            //
            btnAddBook.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddBook.Location = new Point(830, 12);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(116, 32);
            btnAddBook.TabIndex = 4;
            btnAddBook.Text = "+ 책 등록";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            //
            // dgvBooks
            //
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.AllowUserToResizeRows = false;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.BackgroundColor = Color.White;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Columns.AddRange(new DataGridViewColumn[] { colId, colTitle, colAuthor, colCategory, colStatus, colBorrower, colDue });
            dgvBooks.DataSource = bindingSource1;
            dgvBooks.Dock = DockStyle.Fill;
            dgvBooks.Location = new Point(0, 56);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowTemplate.Height = 28;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(960, 466);
            dgvBooks.TabIndex = 1;
            dgvBooks.CellFormatting += dgvBooks_CellFormatting;
            dgvBooks.CurrentCellChanged += dgvBooks_CurrentCellChanged;
            //
            // colId
            //
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colId.DataPropertyName = "Id";
            colId.DefaultCellStyle = dataGridViewCellStyle1;
            colId.FillWeight = 7F;
            colId.HeaderText = "번호";
            colId.Name = "colId";
            colId.ReadOnly = true;
            //
            // colTitle
            //
            colTitle.DataPropertyName = "Title";
            colTitle.FillWeight = 30F;
            colTitle.HeaderText = "제목";
            colTitle.Name = "colTitle";
            colTitle.ReadOnly = true;
            //
            // colAuthor
            //
            colAuthor.DataPropertyName = "Author";
            colAuthor.FillWeight = 16F;
            colAuthor.HeaderText = "저자";
            colAuthor.Name = "colAuthor";
            colAuthor.ReadOnly = true;
            //
            // colCategory
            //
            colCategory.DataPropertyName = "Category";
            colCategory.FillWeight = 9F;
            colCategory.HeaderText = "분류";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            //
            // colStatus
            //
            colStatus.DataPropertyName = "StatusText";
            colStatus.FillWeight = 11F;
            colStatus.HeaderText = "상태";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            //
            // colBorrower
            //
            colBorrower.DataPropertyName = "Borrower";
            colBorrower.FillWeight = 11F;
            colBorrower.HeaderText = "대여자";
            colBorrower.Name = "colBorrower";
            colBorrower.ReadOnly = true;
            //
            // colDue
            //
            dataGridViewCellStyle2.Format = "yyyy-MM-dd";
            colDue.DataPropertyName = "DueOn";
            colDue.DefaultCellStyle = dataGridViewCellStyle2;
            colDue.FillWeight = 14F;
            colDue.HeaderText = "반납 예정일";
            colDue.Name = "colDue";
            colDue.ReadOnly = true;
            //
            // pnlBottom
            //
            pnlBottom.Controls.Add(btnDeleteBook);
            pnlBottom.Controls.Add(btnReturn);
            pnlBottom.Controls.Add(btnBorrow);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 522);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(960, 56);
            pnlBottom.TabIndex = 2;
            //
            // btnBorrow
            //
            btnBorrow.BackColor = Color.FromArgb(52, 120, 200);
            btnBorrow.FlatStyle = FlatStyle.Flat;
            btnBorrow.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            btnBorrow.ForeColor = Color.White;
            btnBorrow.Location = new Point(12, 10);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(120, 36);
            btnBorrow.TabIndex = 0;
            btnBorrow.Text = "대여";
            btnBorrow.UseVisualStyleBackColor = false;
            btnBorrow.Click += btnBorrow_Click;
            //
            // btnReturn
            //
            btnReturn.Location = new Point(140, 10);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(120, 36);
            btnReturn.TabIndex = 1;
            btnReturn.Text = "반납";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            //
            // btnDeleteBook
            //
            btnDeleteBook.Location = new Point(268, 10);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(120, 36);
            btnDeleteBook.TabIndex = 2;
            btnDeleteBook.Text = "책 삭제";
            btnDeleteBook.UseVisualStyleBackColor = true;
            btnDeleteBook.Click += btnDeleteBook_Click;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, lblCount, lblOverdue });
            statusStrip1.Location = new Point(0, 578);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(960, 22);
            statusStrip1.TabIndex = 3;
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(700, 17);
            lblStatus.Spring = true;
            lblStatus.Text = "책을 고르고 대여 · 반납을 눌러 보세요";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblCount
            //
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(180, 17);
            lblCount.Text = "전체 0권";
            //
            // lblOverdue
            //
            lblOverdue.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblOverdue.ForeColor = Color.Firebrick;
            lblOverdue.Name = "lblOverdue";
            lblOverdue.Size = new Size(0, 17);
            //
            // LibraryForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(960, 600);
            Controls.Add(dgvBooks);
            Controls.Add(pnlBottom);
            Controls.Add(pnlSearch);
            Controls.Add(statusStrip1);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(760, 420);
            Name = "LibraryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "12 도서 대여 관리 (미니 프로젝트)";
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            pnlBottom.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSearch;
        private Button btnAddBook;
        private CheckBox chkAvailableOnly;
        private ComboBox cboCategory;
        private TextBox txtSearch;
        private Label lblSearch;
        private DataGridView dgvBooks;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colAuthor;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colBorrower;
        private DataGridViewTextBoxColumn colDue;
        private BindingSource bindingSource1;
        private Panel pnlBottom;
        private Button btnDeleteBook;
        private Button btnReturn;
        private Button btnBorrow;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblCount;
        private ToolStripStatusLabel lblOverdue;
    }
}
