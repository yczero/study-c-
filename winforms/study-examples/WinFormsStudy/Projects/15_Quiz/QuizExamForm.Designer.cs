namespace WinFormsStudy.Projects
{
    partial class QuizExamForm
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
            pnlTop = new Panel();
            lblInfo = new Label();
            lblTimer = new Label();
            flpNumbers = new FlowLayoutPanel();
            pnlQuestion = new Panel();
            pnlAnswer = new Panel();
            lblQuestionText = new Label();
            lblQuestionNo = new Label();
            pnlBottom = new Panel();
            btnPrev = new Button();
            btnNext = new Button();
            chkMark = new CheckBox();
            btnSubmit = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            pnlTop.SuspendLayout();
            pnlQuestion.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            //
            // pnlTop
            //
            pnlTop.BackColor = Color.FromArgb(52, 120, 200);
            pnlTop.Controls.Add(lblInfo);
            pnlTop.Controls.Add(lblTimer);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(720, 52);
            pnlTop.TabIndex = 0;
            //
            // lblInfo
            //
            lblInfo.AutoSize = true;
            lblInfo.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            lblInfo.ForeColor = Color.White;
            lblInfo.Location = new Point(16, 14);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(200, 20);
            lblInfo.TabIndex = 0;
            lblInfo.Text = "이름 · 과목 · 10문제";
            //
            // lblTimer
            //
            lblTimer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTimer.Font = new Font("맑은 고딕", 16F, FontStyle.Bold);
            lblTimer.ForeColor = Color.White;
            lblTimer.Location = new Point(560, 8);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(144, 36);
            lblTimer.TabIndex = 1;
            lblTimer.Text = "⏱ 05:00";
            lblTimer.TextAlign = ContentAlignment.MiddleRight;
            //
            // flpNumbers
            //
            flpNumbers.BackColor = Color.FromArgb(240, 244, 250);
            flpNumbers.Dock = DockStyle.Top;
            flpNumbers.Location = new Point(0, 52);
            flpNumbers.Name = "flpNumbers";
            flpNumbers.Padding = new Padding(10, 6, 10, 6);
            flpNumbers.Size = new Size(720, 52);
            flpNumbers.TabIndex = 1;
            //
            // pnlQuestion
            //
            pnlQuestion.Controls.Add(pnlAnswer);
            pnlQuestion.Controls.Add(lblQuestionText);
            pnlQuestion.Controls.Add(lblQuestionNo);
            pnlQuestion.Dock = DockStyle.Fill;
            pnlQuestion.Location = new Point(0, 104);
            pnlQuestion.Name = "pnlQuestion";
            pnlQuestion.Padding = new Padding(24, 12, 24, 8);
            pnlQuestion.Size = new Size(720, 396);
            pnlQuestion.TabIndex = 2;
            //
            // pnlAnswer
            //
            pnlAnswer.Dock = DockStyle.Fill;
            pnlAnswer.Location = new Point(24, 120);
            pnlAnswer.Name = "pnlAnswer";
            pnlAnswer.Size = new Size(672, 268);
            pnlAnswer.TabIndex = 2;
            //
            // lblQuestionText
            //
            lblQuestionText.Dock = DockStyle.Top;
            lblQuestionText.Font = new Font("맑은 고딕", 14F, FontStyle.Bold);
            lblQuestionText.Location = new Point(24, 42);
            lblQuestionText.Name = "lblQuestionText";
            lblQuestionText.Size = new Size(672, 78);
            lblQuestionText.TabIndex = 1;
            lblQuestionText.Text = "문제 글";
            //
            // lblQuestionNo
            //
            lblQuestionNo.Dock = DockStyle.Top;
            lblQuestionNo.ForeColor = Color.Gray;
            lblQuestionNo.Location = new Point(24, 12);
            lblQuestionNo.Name = "lblQuestionNo";
            lblQuestionNo.Size = new Size(672, 30);
            lblQuestionNo.TabIndex = 0;
            lblQuestionNo.Text = "문제 1 / 10 · 객관식";
            //
            // pnlBottom
            //
            pnlBottom.BackColor = Color.FromArgb(240, 244, 250);
            pnlBottom.Controls.Add(btnPrev);
            pnlBottom.Controls.Add(btnNext);
            pnlBottom.Controls.Add(chkMark);
            pnlBottom.Controls.Add(btnSubmit);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 500);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(720, 60);
            pnlBottom.TabIndex = 3;
            //
            // btnPrev
            //
            btnPrev.Location = new Point(16, 12);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(100, 36);
            btnPrev.TabIndex = 0;
            btnPrev.Text = "◀ 이전";
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            //
            // btnNext
            //
            btnNext.Location = new Point(124, 12);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(100, 36);
            btnNext.TabIndex = 1;
            btnNext.Text = "다음 ▶";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            //
            // chkMark
            //
            chkMark.Appearance = Appearance.Button;
            chkMark.Location = new Point(244, 12);
            chkMark.Name = "chkMark";
            chkMark.Size = new Size(140, 36);
            chkMark.TabIndex = 2;
            chkMark.Text = "☆ 나중에 보기";
            chkMark.TextAlign = ContentAlignment.MiddleCenter;
            chkMark.UseVisualStyleBackColor = true;
            chkMark.CheckedChanged += chkMark_CheckedChanged;
            //
            // btnSubmit
            //
            btnSubmit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSubmit.BackColor = Color.FromArgb(52, 120, 200);
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(584, 12);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(120, 36);
            btnSubmit.TabIndex = 3;
            btnSubmit.Text = "제출";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            //
            // timer1
            //
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            //
            // QuizExamForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(720, 560);
            Controls.Add(pnlQuestion);
            Controls.Add(pnlBottom);
            Controls.Add(flpNumbers);
            Controls.Add(pnlTop);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(600, 480);
            Name = "QuizExamForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "시험 중";
            FormClosing += QuizExamForm_FormClosing;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlQuestion.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblInfo;
        private Label lblTimer;
        private FlowLayoutPanel flpNumbers;
        private Panel pnlQuestion;
        private Panel pnlAnswer;
        private Label lblQuestionText;
        private Label lblQuestionNo;
        private Panel pnlBottom;
        private Button btnPrev;
        private Button btnNext;
        private CheckBox chkMark;
        private Button btnSubmit;
        private System.Windows.Forms.Timer timer1;
    }
}
