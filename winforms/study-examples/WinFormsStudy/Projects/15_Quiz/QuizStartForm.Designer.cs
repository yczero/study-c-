namespace WinFormsStudy.Projects
{
    partial class QuizStartForm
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
            grpSetup = new GroupBox();
            lblName = new Label();
            txtName = new TextBox();
            lblSubject = new Label();
            cboSubject = new ComboBox();
            lblAvailable = new Label();
            lblCount = new Label();
            nudCount = new NumericUpDown();
            lblTime = new Label();
            cboTime = new ComboBox();
            chkShuffle = new CheckBox();
            btnStart = new Button();
            btnBank = new Button();
            lblHistory = new Label();
            dgvHistory = new DataGridView();
            colAt = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colSubject = new DataGridViewTextBoxColumn();
            colScore = new DataGridViewTextBoxColumn();
            errorProvider1 = new ErrorProvider(components);
            grpSetup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.BackColor = Color.FromArgb(52, 120, 200);
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("맑은 고딕", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(16, 0, 0, 0);
            lblTitle.Size = new Size(640, 56);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📝 시험 보기";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // grpSetup
            //
            grpSetup.Controls.Add(lblName);
            grpSetup.Controls.Add(txtName);
            grpSetup.Controls.Add(lblSubject);
            grpSetup.Controls.Add(cboSubject);
            grpSetup.Controls.Add(lblAvailable);
            grpSetup.Controls.Add(lblCount);
            grpSetup.Controls.Add(nudCount);
            grpSetup.Controls.Add(lblTime);
            grpSetup.Controls.Add(cboTime);
            grpSetup.Controls.Add(chkShuffle);
            grpSetup.Location = new Point(20, 72);
            grpSetup.Name = "grpSetup";
            grpSetup.Size = new Size(600, 200);
            grpSetup.TabIndex = 1;
            grpSetup.TabStop = false;
            grpSetup.Text = "시험 설정";
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 36);
            lblName.Name = "lblName";
            lblName.Size = new Size(37, 19);
            lblName.TabIndex = 0;
            lblName.Text = "이름";
            //
            // txtName
            //
            txtName.Location = new Point(110, 33);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "예) 홍길동";
            txtName.Size = new Size(200, 25);
            txtName.TabIndex = 1;
            //
            // lblSubject
            //
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(20, 76);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(37, 19);
            lblSubject.TabIndex = 2;
            lblSubject.Text = "과목";
            //
            // cboSubject
            //
            cboSubject.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSubject.Location = new Point(110, 73);
            cboSubject.Name = "cboSubject";
            cboSubject.Size = new Size(200, 25);
            cboSubject.TabIndex = 3;
            cboSubject.SelectedIndexChanged += cboSubject_SelectedIndexChanged;
            //
            // lblAvailable
            //
            lblAvailable.AutoSize = true;
            lblAvailable.ForeColor = Color.Gray;
            lblAvailable.Location = new Point(320, 76);
            lblAvailable.Name = "lblAvailable";
            lblAvailable.Size = new Size(110, 19);
            lblAvailable.TabIndex = 4;
            lblAvailable.Text = "(문제 0개 있음)";
            //
            // lblCount
            //
            lblCount.AutoSize = true;
            lblCount.Location = new Point(20, 116);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(65, 19);
            lblCount.TabIndex = 5;
            lblCount.Text = "문제 수";
            //
            // nudCount
            //
            nudCount.Location = new Point(110, 114);
            nudCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCount.Name = "nudCount";
            nudCount.Size = new Size(80, 25);
            nudCount.TabIndex = 6;
            nudCount.Value = new decimal(new int[] { 5, 0, 0, 0 });
            //
            // lblTime
            //
            lblTime.AutoSize = true;
            lblTime.Location = new Point(20, 156);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(65, 19);
            lblTime.TabIndex = 7;
            lblTime.Text = "제한 시간";
            //
            // cboTime
            //
            cboTime.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTime.Items.AddRange(new object[] { "제한 없음", "1분", "3분", "5분", "10분" });
            cboTime.Location = new Point(110, 153);
            cboTime.Name = "cboTime";
            cboTime.Size = new Size(120, 25);
            cboTime.TabIndex = 8;
            //
            // chkShuffle
            //
            chkShuffle.AutoSize = true;
            chkShuffle.Checked = true;
            chkShuffle.CheckState = CheckState.Checked;
            chkShuffle.Location = new Point(320, 155);
            chkShuffle.Name = "chkShuffle";
            chkShuffle.Size = new Size(120, 23);
            chkShuffle.TabIndex = 9;
            chkShuffle.Text = "보기 순서 섞기";
            chkShuffle.UseVisualStyleBackColor = true;
            //
            // btnStart
            //
            btnStart.BackColor = Color.FromArgb(52, 120, 200);
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(20, 286);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(290, 48);
            btnStart.TabIndex = 2;
            btnStart.Text = "시험 시작 ▶";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            //
            // btnBank
            //
            btnBank.Font = new Font("맑은 고딕", 11F);
            btnBank.Location = new Point(330, 286);
            btnBank.Name = "btnBank";
            btnBank.Size = new Size(290, 48);
            btnBank.TabIndex = 3;
            btnBank.Text = "📚 문제 은행 관리";
            btnBank.UseVisualStyleBackColor = true;
            btnBank.Click += btnBank_Click;
            //
            // lblHistory
            //
            lblHistory.AutoSize = true;
            lblHistory.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblHistory.Location = new Point(20, 350);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(65, 19);
            lblHistory.TabIndex = 4;
            lblHistory.Text = "최근 기록";
            //
            // dgvHistory
            //
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.Columns.AddRange(new DataGridViewColumn[] { colAt, colName, colSubject, colScore });
            dgvHistory.Location = new Point(20, 376);
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(600, 164);
            dgvHistory.TabIndex = 5;
            //
            // colAt
            //
            colAt.DataPropertyName = "At";
            colAt.DefaultCellStyle = new DataGridViewCellStyle { Format = "MM-dd HH:mm" };
            colAt.FillWeight = 24F;
            colAt.HeaderText = "날짜";
            colAt.Name = "colAt";
            colAt.ReadOnly = true;
            //
            // colName
            //
            colName.DataPropertyName = "Name";
            colName.FillWeight = 20F;
            colName.HeaderText = "이름";
            colName.Name = "colName";
            colName.ReadOnly = true;
            //
            // colSubject
            //
            colSubject.DataPropertyName = "Subject";
            colSubject.FillWeight = 26F;
            colSubject.HeaderText = "과목";
            colSubject.Name = "colSubject";
            colSubject.ReadOnly = true;
            //
            // colScore
            //
            colScore.DataPropertyName = "ScoreText";
            colScore.FillWeight = 30F;
            colScore.HeaderText = "점수";
            colScore.Name = "colScore";
            colScore.ReadOnly = true;
            //
            // errorProvider1
            //
            errorProvider1.ContainerControl = this;
            //
            // QuizStartForm
            //
            AcceptButton = btnStart;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(640, 560);
            Controls.Add(dgvHistory);
            Controls.Add(lblHistory);
            Controls.Add(btnBank);
            Controls.Add(btnStart);
            Controls.Add(grpSetup);
            Controls.Add(lblTitle);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(656, 480);
            Name = "QuizStartForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "15 시험 문제 프로그램";
            grpSetup.ResumeLayout(false);
            grpSetup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpSetup;
        private Label lblName;
        private TextBox txtName;
        private Label lblSubject;
        private ComboBox cboSubject;
        private Label lblAvailable;
        private Label lblCount;
        private NumericUpDown nudCount;
        private Label lblTime;
        private ComboBox cboTime;
        private CheckBox chkShuffle;
        private Button btnStart;
        private Button btnBank;
        private Label lblHistory;
        private DataGridView dgvHistory;
        private DataGridViewTextBoxColumn colAt;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colSubject;
        private DataGridViewTextBoxColumn colScore;
        private ErrorProvider errorProvider1;
    }
}
