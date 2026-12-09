namespace WinFormsStudy.Projects
{
    partial class QuestionBankForm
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
            splitContainer1 = new SplitContainer();
            tvSubjects = new TreeView();
            dgvQuestions = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colType = new DataGridViewTextBoxColumn();
            colText = new DataGridViewTextBoxColumn();
            colAnswer = new DataGridViewTextBoxColumn();
            pnlBottom = new Panel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            lblCount = new Label();
            lblStatus = new Label();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvQuestions).BeginInit();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            //
            // splitContainer1
            //
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            //
            // splitContainer1.Panel1
            //
            splitContainer1.Panel1.Controls.Add(tvSubjects);
            //
            // splitContainer1.Panel2
            //
            splitContainer1.Panel2.Controls.Add(dgvQuestions);
            splitContainer1.Size = new Size(860, 484);
            splitContainer1.SplitterDistance = 200;
            splitContainer1.TabIndex = 0;
            //
            // tvSubjects
            //
            tvSubjects.Dock = DockStyle.Fill;
            tvSubjects.Font = new Font("맑은 고딕", 11F);
            tvSubjects.HideSelection = false;
            tvSubjects.ItemHeight = 28;
            tvSubjects.Location = new Point(0, 0);
            tvSubjects.Name = "tvSubjects";
            tvSubjects.Size = new Size(200, 484);
            tvSubjects.TabIndex = 0;
            tvSubjects.AfterSelect += tvSubjects_AfterSelect;
            //
            // dgvQuestions
            //
            dgvQuestions.AllowUserToAddRows = false;
            dgvQuestions.AllowUserToDeleteRows = false;
            dgvQuestions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvQuestions.BackgroundColor = Color.White;
            dgvQuestions.Columns.AddRange(new DataGridViewColumn[] { colId, colType, colText, colAnswer });
            dgvQuestions.Dock = DockStyle.Fill;
            dgvQuestions.Location = new Point(0, 0);
            dgvQuestions.MultiSelect = false;
            dgvQuestions.Name = "dgvQuestions";
            dgvQuestions.ReadOnly = true;
            dgvQuestions.RowHeadersVisible = false;
            dgvQuestions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvQuestions.Size = new Size(656, 484);
            dgvQuestions.TabIndex = 0;
            dgvQuestions.CellDoubleClick += dgvQuestions_CellDoubleClick;
            //
            // colId
            //
            colId.DataPropertyName = "Id";
            colId.FillWeight = 8F;
            colId.HeaderText = "번호";
            colId.Name = "colId";
            colId.ReadOnly = true;
            //
            // colType
            //
            colType.DataPropertyName = "TypeText";
            colType.FillWeight = 18F;
            colType.HeaderText = "유형";
            colType.Name = "colType";
            colType.ReadOnly = true;
            //
            // colText
            //
            colText.DataPropertyName = "Text";
            colText.FillWeight = 52F;
            colText.HeaderText = "문제";
            colText.Name = "colText";
            colText.ReadOnly = true;
            //
            // colAnswer
            //
            colAnswer.DataPropertyName = "AnswerText";
            colAnswer.FillWeight = 22F;
            colAnswer.HeaderText = "정답";
            colAnswer.Name = "colAnswer";
            colAnswer.ReadOnly = true;
            //
            // pnlBottom
            //
            pnlBottom.BackColor = Color.FromArgb(240, 244, 250);
            pnlBottom.Controls.Add(btnAdd);
            pnlBottom.Controls.Add(btnEdit);
            pnlBottom.Controls.Add(btnDelete);
            pnlBottom.Controls.Add(lblCount);
            pnlBottom.Controls.Add(lblStatus);
            pnlBottom.Controls.Add(btnClose);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 484);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(860, 56);
            pnlBottom.TabIndex = 1;
            //
            // btnAdd
            //
            btnAdd.Location = new Point(12, 10);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(96, 36);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+ 추가";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            //
            // btnEdit
            //
            btnEdit.Location = new Point(114, 10);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(96, 36);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "수정";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            //
            // btnDelete
            //
            btnDelete.Location = new Point(216, 10);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(96, 36);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "삭제";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // lblCount
            //
            lblCount.AutoSize = true;
            lblCount.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblCount.Location = new Point(330, 18);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(90, 19);
            lblCount.TabIndex = 3;
            lblCount.Text = "전체: 0문제";
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.FromArgb(40, 150, 90);
            lblStatus.Location = new Point(480, 18);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 19);
            lblStatus.TabIndex = 4;
            //
            // btnClose
            //
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(752, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(96, 36);
            btnClose.TabIndex = 5;
            btnClose.Text = "닫기";
            btnClose.UseVisualStyleBackColor = true;
            //
            // QuestionBankForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnClose;
            ClientSize = new Size(860, 540);
            Controls.Add(splitContainer1);
            Controls.Add(pnlBottom);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(700, 400);
            Name = "QuestionBankForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "문제 은행 관리";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvQuestions).EndInit();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private TreeView tvSubjects;
        private DataGridView dgvQuestions;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colText;
        private DataGridViewTextBoxColumn colAnswer;
        private Panel pnlBottom;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Label lblCount;
        private Label lblStatus;
        private Button btnClose;
    }
}
