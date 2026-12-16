namespace WinFormsStudy.Projects
{
    partial class CardView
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlPriority = new Panel();
            lblTitle = new Label();
            lblInfo = new Label();
            flpTags = new FlowLayoutPanel();
            prgCheck = new ProgressBar();
            lblCheck = new Label();
            SuspendLayout();
            //
            // pnlPriority
            //
            pnlPriority.BackColor = Color.FromArgb(245, 158, 11);
            pnlPriority.Dock = DockStyle.Left;
            pnlPriority.Location = new Point(0, 0);
            pnlPriority.Name = "pnlPriority";
            pnlPriority.Size = new Size(6, 100);
            pnlPriority.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.AutoEllipsis = true;
            lblTitle.Font = new Font("맑은 고딕", 10.5F, FontStyle.Bold);
            lblTitle.Location = new Point(14, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(236, 22);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "카드 제목";
            //
            // lblInfo
            //
            lblInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblInfo.AutoEllipsis = true;
            lblInfo.Font = new Font("맑은 고딕", 9F);
            lblInfo.ForeColor = Color.DimGray;
            lblInfo.Location = new Point(14, 32);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(236, 18);
            lblInfo.TabIndex = 2;
            lblInfo.Text = "마감일 없음";
            //
            // flpTags
            //
            flpTags.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flpTags.Location = new Point(12, 54);
            flpTags.Name = "flpTags";
            flpTags.Size = new Size(238, 22);
            flpTags.TabIndex = 3;
            flpTags.WrapContents = false;
            //
            // prgCheck
            //
            prgCheck.Location = new Point(14, 82);
            prgCheck.Name = "prgCheck";
            prgCheck.Size = new Size(140, 10);
            prgCheck.TabIndex = 4;
            //
            // lblCheck
            //
            lblCheck.AutoSize = true;
            lblCheck.Font = new Font("맑은 고딕", 8.5F);
            lblCheck.ForeColor = Color.DimGray;
            lblCheck.Location = new Point(160, 77);
            lblCheck.Name = "lblCheck";
            lblCheck.Size = new Size(40, 15);
            lblCheck.TabIndex = 5;
            lblCheck.Text = "☑ 0/0";
            //
            // CardView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            Controls.Add(lblCheck);
            Controls.Add(prgCheck);
            Controls.Add(flpTags);
            Controls.Add(lblInfo);
            Controls.Add(lblTitle);
            Controls.Add(pnlPriority);
            Cursor = Cursors.Hand;
            Margin = new Padding(0, 0, 0, 8);
            Name = "CardView";
            Size = new Size(260, 100);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlPriority;
        private Label lblTitle;
        private Label lblInfo;
        private FlowLayoutPanel flpTags;
        private ProgressBar prgCheck;
        private Label lblCheck;
    }
}
