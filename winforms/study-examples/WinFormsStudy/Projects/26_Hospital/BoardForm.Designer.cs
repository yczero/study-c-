namespace WinFormsStudy.Projects
{
    partial class BoardForm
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
            tblBoard = new TableLayoutPanel();
            lblCall = new Label();
            pnlTop = new Panel();
            lblHospital = new Label();
            lblClock = new Label();
            pnlNotice = new Panel();
            lblNotice = new Label();
            timerClock = new System.Windows.Forms.Timer(components);
            timerNotice = new System.Windows.Forms.Timer(components);
            tblBoard.SuspendLayout();
            pnlTop.SuspendLayout();
            pnlNotice.SuspendLayout();
            SuspendLayout();
            //
            // tblBoard
            //
            tblBoard.Dock = DockStyle.Fill;
            tblBoard.Padding = new Padding(16);
            tblBoard.Location = new Point(0, 90);
            tblBoard.Size = new Size(1000, 470);
            tblBoard.Name = "tblBoard";
            tblBoard.TabIndex = 0;
            //
            // lblCall
            //
            lblCall.Dock = DockStyle.Fill;
            lblCall.Visible = false;
            lblCall.Font = new Font("맑은 고딕", 48F, FontStyle.Bold);
            lblCall.TextAlign = ContentAlignment.MiddleCenter;
            lblCall.BackColor = Color.FromArgb(255, 202, 40);
            lblCall.ForeColor = Color.Black;
            lblCall.Location = new Point(0, 90);
            lblCall.Size = new Size(1000, 470);
            lblCall.Name = "lblCall";
            lblCall.TabIndex = 1;
            lblCall.Text = "";
            //
            // pnlTop
            //
            pnlTop.Controls.Add(lblHospital);
            pnlTop.Controls.Add(lblClock);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Size = new Size(1000, 90);
            pnlTop.Name = "pnlTop";
            pnlTop.TabIndex = 2;
            //
            // lblHospital
            //
            lblHospital.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHospital.Font = new Font("맑은 고딕", 28F, FontStyle.Bold);
            lblHospital.ForeColor = Color.White;
            lblHospital.Location = new Point(20, 14);
            lblHospital.Size = new Size(680, 62);
            lblHospital.Name = "lblHospital";
            lblHospital.TabIndex = 0;
            lblHospital.Text = "";
            //
            // lblClock
            //
            lblClock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblClock.Font = new Font("맑은 고딕", 28F, FontStyle.Bold);
            lblClock.ForeColor = Color.White;
            lblClock.TextAlign = ContentAlignment.MiddleRight;
            lblClock.Location = new Point(700, 14);
            lblClock.Size = new Size(280, 62);
            lblClock.Name = "lblClock";
            lblClock.TabIndex = 1;
            lblClock.Text = "";
            //
            // pnlNotice
            //
            pnlNotice.Controls.Add(lblNotice);
            pnlNotice.Dock = DockStyle.Bottom;
            pnlNotice.BackColor = Color.Black;
            pnlNotice.Location = new Point(0, 560);
            pnlNotice.Size = new Size(1000, 60);
            pnlNotice.Name = "pnlNotice";
            pnlNotice.TabIndex = 3;
            //
            // lblNotice
            //
            lblNotice.AutoSize = true;
            lblNotice.Font = new Font("맑은 고딕", 18F, FontStyle.Bold);
            lblNotice.ForeColor = Color.Gold;
            lblNotice.Location = new Point(0, 12);
            lblNotice.Size = new Size(100, 36);
            lblNotice.Name = "lblNotice";
            lblNotice.TabIndex = 0;
            lblNotice.Text = "";
            //
            // timerClock
            //
            timerClock.Enabled = true;
            timerClock.Interval = 1000;
            timerClock.Tick += timerClock_Tick;
            //
            // timerNotice
            //
            timerNotice.Enabled = true;
            timerNotice.Interval = 30;
            timerNotice.Tick += timerNotice_Tick;
            //
            // BoardForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1000, 620);
            Controls.Add(tblBoard);
            Controls.Add(lblCall);
            Controls.Add(pnlTop);
            Controls.Add(pnlNotice);
            Font = new Font("맑은 고딕", 10F);
            KeyPreview = true;
            MinimumSize = new Size(700, 420);
            Name = "BoardForm";
            Text = "전광판";
            FormClosed += BoardForm_FormClosed;
            KeyDown += BoardForm_KeyDown;
            tblBoard.ResumeLayout(false);
            tblBoard.PerformLayout();
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlNotice.ResumeLayout(false);
            pnlNotice.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel tblBoard;
        private Label lblCall;
        private Panel pnlTop;
        private Label lblHospital;
        private Label lblClock;
        private Panel pnlNotice;
        private Label lblNotice;
        private System.Windows.Forms.Timer timerClock;
        private System.Windows.Forms.Timer timerNotice;
    }
}
