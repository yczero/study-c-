namespace WinFormsStudy.Projects
{
    partial class QuizResultForm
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
            pnlTop = new Panel();
            lblScore = new Label();
            lblDetail = new Label();
            picChart = new PictureBox();
            pnlReview = new Panel();
            txtReview = new TextBox();
            lvReview = new ListView();
            colNo = new ColumnHeader();
            colOx = new ColumnHeader();
            colText = new ColumnHeader();
            chkWrongOnly = new CheckBox();
            pnlBottom = new Panel();
            btnRetryWrong = new Button();
            btnClose = new Button();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picChart).BeginInit();
            pnlReview.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            //
            // pnlTop
            //
            pnlTop.BackColor = Color.FromArgb(240, 244, 250);
            pnlTop.Controls.Add(lblScore);
            pnlTop.Controls.Add(lblDetail);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(780, 96);
            pnlTop.TabIndex = 0;
            //
            // lblScore
            //
            lblScore.AutoSize = true;
            lblScore.Font = new Font("맑은 고딕", 28F, FontStyle.Bold);
            lblScore.Location = new Point(16, 4);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(110, 51);
            lblScore.TabIndex = 0;
            lblScore.Text = "80점";
            //
            // lblDetail
            //
            lblDetail.AutoSize = true;
            lblDetail.ForeColor = Color.DimGray;
            lblDetail.Location = new Point(22, 62);
            lblDetail.Name = "lblDetail";
            lblDetail.Size = new Size(300, 19);
            lblDetail.TabIndex = 1;
            lblDetail.Text = "이름 · 과목 · 8 / 10 맞음 · 걸린 시간";
            //
            // picChart
            //
            picChart.BackColor = Color.White;
            picChart.BorderStyle = BorderStyle.FixedSingle;
            picChart.Dock = DockStyle.Left;
            picChart.Location = new Point(0, 96);
            picChart.Name = "picChart";
            picChart.Size = new Size(320, 388);
            picChart.TabIndex = 1;
            picChart.TabStop = false;
            picChart.Paint += picChart_Paint;
            picChart.Resize += picChart_Resize;
            //
            // pnlReview
            //
            pnlReview.Controls.Add(txtReview);
            pnlReview.Controls.Add(lvReview);
            pnlReview.Controls.Add(chkWrongOnly);
            pnlReview.Dock = DockStyle.Fill;
            pnlReview.Location = new Point(320, 96);
            pnlReview.Name = "pnlReview";
            pnlReview.Padding = new Padding(10, 4, 10, 0);
            pnlReview.Size = new Size(460, 388);
            pnlReview.TabIndex = 2;
            //
            // txtReview
            //
            txtReview.BackColor = Color.FromArgb(252, 250, 240);
            txtReview.Dock = DockStyle.Fill;
            txtReview.Location = new Point(10, 231);
            txtReview.Multiline = true;
            txtReview.Name = "txtReview";
            txtReview.ReadOnly = true;
            txtReview.ScrollBars = ScrollBars.Vertical;
            txtReview.Size = new Size(440, 157);
            txtReview.TabIndex = 2;
            //
            // lvReview
            //
            lvReview.Columns.AddRange(new ColumnHeader[] { colNo, colOx, colText });
            lvReview.Dock = DockStyle.Top;
            lvReview.FullRowSelect = true;
            lvReview.HideSelection = false;
            lvReview.Location = new Point(10, 31);
            lvReview.MultiSelect = false;
            lvReview.Name = "lvReview";
            lvReview.Size = new Size(440, 200);
            lvReview.TabIndex = 1;
            lvReview.UseCompatibleStateImageBehavior = false;
            lvReview.View = View.Details;
            lvReview.SelectedIndexChanged += lvReview_SelectedIndexChanged;
            //
            // colNo
            //
            colNo.Text = "번호";
            colNo.Width = 50;
            //
            // colOx
            //
            colOx.Text = "○/×";
            colOx.TextAlign = HorizontalAlignment.Center;
            colOx.Width = 50;
            //
            // colText
            //
            colText.Text = "문제";
            colText.Width = 320;
            //
            // chkWrongOnly
            //
            chkWrongOnly.Dock = DockStyle.Top;
            chkWrongOnly.Location = new Point(10, 4);
            chkWrongOnly.Name = "chkWrongOnly";
            chkWrongOnly.Size = new Size(440, 27);
            chkWrongOnly.TabIndex = 0;
            chkWrongOnly.Text = "틀린 문제만 보기";
            chkWrongOnly.UseVisualStyleBackColor = true;
            chkWrongOnly.CheckedChanged += chkWrongOnly_CheckedChanged;
            //
            // pnlBottom
            //
            pnlBottom.Controls.Add(btnRetryWrong);
            pnlBottom.Controls.Add(btnClose);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 484);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(780, 56);
            pnlBottom.TabIndex = 3;
            //
            // btnRetryWrong
            //
            btnRetryWrong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRetryWrong.Location = new Point(468, 10);
            btnRetryWrong.Name = "btnRetryWrong";
            btnRetryWrong.Size = new Size(180, 36);
            btnRetryWrong.TabIndex = 0;
            btnRetryWrong.Text = "틀린 문제 다시 풀기";
            btnRetryWrong.UseVisualStyleBackColor = true;
            btnRetryWrong.Click += btnRetryWrong_Click;
            //
            // btnClose
            //
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(656, 10);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(110, 36);
            btnClose.TabIndex = 1;
            btnClose.Text = "닫기";
            btnClose.UseVisualStyleBackColor = true;
            //
            // QuizResultForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnClose;
            ClientSize = new Size(780, 540);
            Controls.Add(pnlReview);
            Controls.Add(picChart);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(700, 480);
            Name = "QuizResultForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "시험 결과";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picChart).EndInit();
            pnlReview.ResumeLayout(false);
            pnlReview.PerformLayout();
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblScore;
        private Label lblDetail;
        private PictureBox picChart;
        private Panel pnlReview;
        private TextBox txtReview;
        private ListView lvReview;
        private ColumnHeader colNo;
        private ColumnHeader colOx;
        private ColumnHeader colText;
        private CheckBox chkWrongOnly;
        private Panel pnlBottom;
        private Button btnRetryWrong;
        private Button btnClose;
    }
}
