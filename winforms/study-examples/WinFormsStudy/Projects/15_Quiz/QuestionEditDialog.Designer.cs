namespace WinFormsStudy.Projects
{
    partial class QuestionEditDialog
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
            lblSubject = new Label();
            cboSubject = new ComboBox();
            lblType = new Label();
            cboType = new ComboBox();
            lblText = new Label();
            txtText = new TextBox();
            lblAnswer = new Label();
            pnlChoices = new Panel();
            dgvChoices = new DataGridView();
            colChoice = new DataGridViewTextBoxColumn();
            colCorrect = new DataGridViewCheckBoxColumn();
            lblChoicesHint = new Label();
            pnlOx = new Panel();
            rdoAnswerO = new RadioButton();
            rdoAnswerX = new RadioButton();
            pnlShort = new Panel();
            txtShortAnswers = new TextBox();
            lblShortHint = new Label();
            lblExplain = new Label();
            txtExplain = new TextBox();
            lblError = new Label();
            btnOk = new Button();
            btnCancel = new Button();
            errorProvider1 = new ErrorProvider(components);
            pnlChoices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChoices).BeginInit();
            pnlOx.SuspendLayout();
            pnlShort.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            //
            // lblSubject
            //
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(20, 20);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(37, 19);
            lblSubject.TabIndex = 0;
            lblSubject.Text = "과목";
            //
            // cboSubject
            //
            cboSubject.Location = new Point(80, 17);
            cboSubject.Name = "cboSubject";
            cboSubject.Size = new Size(200, 25);
            cboSubject.TabIndex = 1;
            //
            // lblType
            //
            lblType.AutoSize = true;
            lblType.Location = new Point(320, 20);
            lblType.Name = "lblType";
            lblType.Size = new Size(37, 19);
            lblType.TabIndex = 2;
            lblType.Text = "유형";
            //
            // cboType
            //
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.Location = new Point(370, 17);
            cboType.Name = "cboType";
            cboType.Size = new Size(170, 25);
            cboType.TabIndex = 3;
            cboType.SelectedIndexChanged += cboType_SelectedIndexChanged;
            //
            // lblText
            //
            lblText.AutoSize = true;
            lblText.Location = new Point(20, 58);
            lblText.Name = "lblText";
            lblText.Size = new Size(37, 19);
            lblText.TabIndex = 4;
            lblText.Text = "문제";
            //
            // txtText
            //
            txtText.Location = new Point(20, 82);
            txtText.Multiline = true;
            txtText.Name = "txtText";
            txtText.Size = new Size(520, 64);
            txtText.TabIndex = 5;
            //
            // lblAnswer
            //
            lblAnswer.AutoSize = true;
            lblAnswer.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblAnswer.Location = new Point(20, 158);
            lblAnswer.Name = "lblAnswer";
            lblAnswer.Size = new Size(37, 19);
            lblAnswer.TabIndex = 6;
            lblAnswer.Text = "정답";
            //
            // pnlChoices
            //
            pnlChoices.Controls.Add(dgvChoices);
            pnlChoices.Controls.Add(lblChoicesHint);
            pnlChoices.Location = new Point(20, 182);
            pnlChoices.Name = "pnlChoices";
            pnlChoices.Size = new Size(520, 196);
            pnlChoices.TabIndex = 7;
            //
            // dgvChoices
            //
            dgvChoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChoices.BackgroundColor = Color.White;
            dgvChoices.Columns.AddRange(new DataGridViewColumn[] { colChoice, colCorrect });
            dgvChoices.Dock = DockStyle.Fill;
            dgvChoices.Location = new Point(0, 24);
            dgvChoices.Name = "dgvChoices";
            dgvChoices.RowHeadersWidth = 30;
            dgvChoices.Size = new Size(520, 172);
            dgvChoices.TabIndex = 1;
            //
            // colChoice
            //
            colChoice.FillWeight = 82F;
            colChoice.HeaderText = "보기";
            colChoice.Name = "colChoice";
            //
            // colCorrect
            //
            colCorrect.FillWeight = 18F;
            colCorrect.HeaderText = "정답";
            colCorrect.Name = "colCorrect";
            //
            // lblChoicesHint
            //
            lblChoicesHint.Dock = DockStyle.Top;
            lblChoicesHint.ForeColor = Color.Gray;
            lblChoicesHint.Location = new Point(0, 0);
            lblChoicesHint.Name = "lblChoicesHint";
            lblChoicesHint.Size = new Size(520, 24);
            lblChoicesHint.TabIndex = 0;
            lblChoicesHint.Text = "한 줄에 보기 하나, 정답에 체크 (맨 아래 * 줄에 쓰면 줄이 늘어나요)";
            //
            // pnlOx
            //
            pnlOx.Controls.Add(rdoAnswerO);
            pnlOx.Controls.Add(rdoAnswerX);
            pnlOx.Location = new Point(20, 182);
            pnlOx.Name = "pnlOx";
            pnlOx.Size = new Size(520, 196);
            pnlOx.TabIndex = 8;
            pnlOx.Visible = false;
            //
            // rdoAnswerO
            //
            rdoAnswerO.Appearance = Appearance.Button;
            rdoAnswerO.Font = new Font("맑은 고딕", 24F, FontStyle.Bold);
            rdoAnswerO.Location = new Point(20, 20);
            rdoAnswerO.Name = "rdoAnswerO";
            rdoAnswerO.Size = new Size(120, 90);
            rdoAnswerO.TabIndex = 0;
            rdoAnswerO.Text = "O";
            rdoAnswerO.TextAlign = ContentAlignment.MiddleCenter;
            rdoAnswerO.UseVisualStyleBackColor = true;
            //
            // rdoAnswerX
            //
            rdoAnswerX.Appearance = Appearance.Button;
            rdoAnswerX.Font = new Font("맑은 고딕", 24F, FontStyle.Bold);
            rdoAnswerX.Location = new Point(160, 20);
            rdoAnswerX.Name = "rdoAnswerX";
            rdoAnswerX.Size = new Size(120, 90);
            rdoAnswerX.TabIndex = 1;
            rdoAnswerX.Text = "X";
            rdoAnswerX.TextAlign = ContentAlignment.MiddleCenter;
            rdoAnswerX.UseVisualStyleBackColor = true;
            //
            // pnlShort
            //
            pnlShort.Controls.Add(txtShortAnswers);
            pnlShort.Controls.Add(lblShortHint);
            pnlShort.Location = new Point(20, 182);
            pnlShort.Name = "pnlShort";
            pnlShort.Size = new Size(520, 196);
            pnlShort.TabIndex = 9;
            pnlShort.Visible = false;
            //
            // txtShortAnswers
            //
            txtShortAnswers.Dock = DockStyle.Fill;
            txtShortAnswers.Location = new Point(0, 24);
            txtShortAnswers.Multiline = true;
            txtShortAnswers.Name = "txtShortAnswers";
            txtShortAnswers.ScrollBars = ScrollBars.Vertical;
            txtShortAnswers.Size = new Size(520, 172);
            txtShortAnswers.TabIndex = 1;
            //
            // lblShortHint
            //
            lblShortHint.Dock = DockStyle.Top;
            lblShortHint.ForeColor = Color.Gray;
            lblShortHint.Location = new Point(0, 0);
            lblShortHint.Name = "lblShortHint";
            lblShortHint.Size = new Size(520, 24);
            lblShortHint.TabIndex = 0;
            lblShortHint.Text = "인정할 답을 한 줄에 하나씩 (예: Fill 과 DockStyle.Fill 둘 다 정답)";
            //
            // lblExplain
            //
            lblExplain.AutoSize = true;
            lblExplain.Location = new Point(20, 390);
            lblExplain.Name = "lblExplain";
            lblExplain.Size = new Size(37, 19);
            lblExplain.TabIndex = 10;
            lblExplain.Text = "해설";
            //
            // txtExplain
            //
            txtExplain.Location = new Point(20, 414);
            txtExplain.Multiline = true;
            txtExplain.Name = "txtExplain";
            txtExplain.Size = new Size(520, 60);
            txtExplain.TabIndex = 11;
            //
            // lblError
            //
            lblError.ForeColor = Color.FromArgb(200, 50, 50);
            lblError.Location = new Point(20, 486);
            lblError.Name = "lblError";
            lblError.Size = new Size(520, 22);
            lblError.TabIndex = 12;
            //
            // btnOk
            //
            btnOk.Location = new Point(330, 514);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 36);
            btnOk.TabIndex = 13;
            btnOk.Text = "저장";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(440, 514);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 36);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // errorProvider1
            //
            errorProvider1.ContainerControl = this;
            //
            // QuestionEditDialog
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnCancel;
            ClientSize = new Size(564, 566);
            Controls.Add(lblSubject);
            Controls.Add(cboSubject);
            Controls.Add(lblType);
            Controls.Add(cboType);
            Controls.Add(lblText);
            Controls.Add(txtText);
            Controls.Add(lblAnswer);
            Controls.Add(pnlChoices);
            Controls.Add(pnlOx);
            Controls.Add(pnlShort);
            Controls.Add(lblExplain);
            Controls.Add(txtExplain);
            Controls.Add(lblError);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "QuestionEditDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "문제 추가";
            pnlChoices.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChoices).EndInit();
            pnlOx.ResumeLayout(false);
            pnlShort.ResumeLayout(false);
            pnlShort.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSubject;
        private ComboBox cboSubject;
        private Label lblType;
        private ComboBox cboType;
        private Label lblText;
        private TextBox txtText;
        private Label lblAnswer;
        private Panel pnlChoices;
        private DataGridView dgvChoices;
        private DataGridViewTextBoxColumn colChoice;
        private DataGridViewCheckBoxColumn colCorrect;
        private Label lblChoicesHint;
        private Panel pnlOx;
        private RadioButton rdoAnswerO;
        private RadioButton rdoAnswerX;
        private Panel pnlShort;
        private TextBox txtShortAnswers;
        private Label lblShortHint;
        private Label lblExplain;
        private TextBox txtExplain;
        private Label lblError;
        private Button btnOk;
        private Button btnCancel;
        private ErrorProvider errorProvider1;
    }
}
