namespace WinFormsStudy.Projects
{
    partial class ChatServerForm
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
            lblPort = new Label();
            nudPort = new NumericUpDown();
            btnStart = new Button();
            btnStop = new Button();
            lblState = new Label();
            pnlUsers = new Panel();
            lstUsers = new ListBox();
            lblUsers = new Label();
            txtLog = new TextBox();
            pnlBottom = new Panel();
            btnOpenChat = new Button();
            lblHint = new Label();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPort).BeginInit();
            pnlUsers.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            //
            // pnlTop
            //
            pnlTop.BackColor = Color.FromArgb(240, 244, 250);
            pnlTop.Controls.Add(lblPort);
            pnlTop.Controls.Add(nudPort);
            pnlTop.Controls.Add(btnStart);
            pnlTop.Controls.Add(btnStop);
            pnlTop.Controls.Add(lblState);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(640, 60);
            pnlTop.TabIndex = 0;
            //
            // lblPort
            //
            lblPort.AutoSize = true;
            lblPort.Location = new Point(16, 20);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(37, 19);
            lblPort.TabIndex = 0;
            lblPort.Text = "포트";
            //
            // nudPort
            //
            nudPort.Location = new Point(62, 17);
            nudPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            nudPort.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
            nudPort.Name = "nudPort";
            nudPort.Size = new Size(84, 25);
            nudPort.TabIndex = 1;
            nudPort.Value = new decimal(new int[] { 5050, 0, 0, 0 });
            //
            // btnStart
            //
            btnStart.Location = new Point(160, 12);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(100, 36);
            btnStart.TabIndex = 2;
            btnStart.Text = "▶ 시작";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            //
            // btnStop
            //
            btnStop.Location = new Point(268, 12);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(100, 36);
            btnStop.TabIndex = 3;
            btnStop.Text = "■ 멈춤";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            //
            // lblState
            //
            lblState.AutoSize = true;
            lblState.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblState.ForeColor = Color.Gray;
            lblState.Location = new Point(384, 20);
            lblState.Name = "lblState";
            lblState.Size = new Size(50, 19);
            lblState.TabIndex = 4;
            lblState.Text = "● 멈춤";
            //
            // pnlUsers
            //
            pnlUsers.Controls.Add(lstUsers);
            pnlUsers.Controls.Add(lblUsers);
            pnlUsers.Dock = DockStyle.Left;
            pnlUsers.Location = new Point(0, 60);
            pnlUsers.Name = "pnlUsers";
            pnlUsers.Padding = new Padding(10, 6, 4, 6);
            pnlUsers.Size = new Size(170, 360);
            pnlUsers.TabIndex = 1;
            //
            // lstUsers
            //
            lstUsers.Dock = DockStyle.Fill;
            lstUsers.IntegralHeight = false;
            lstUsers.ItemHeight = 17;
            lstUsers.Location = new Point(10, 32);
            lstUsers.Name = "lstUsers";
            lstUsers.Size = new Size(156, 322);
            lstUsers.TabIndex = 1;
            //
            // lblUsers
            //
            lblUsers.Dock = DockStyle.Top;
            lblUsers.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblUsers.Location = new Point(10, 6);
            lblUsers.Name = "lblUsers";
            lblUsers.Size = new Size(156, 26);
            lblUsers.TabIndex = 0;
            lblUsers.Text = "접속자 (0)";
            //
            // txtLog
            //
            txtLog.BackColor = Color.FromArgb(30, 34, 42);
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Consolas", 9.5F);
            txtLog.ForeColor = Color.FromArgb(200, 230, 200);
            txtLog.Location = new Point(170, 60);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(470, 360);
            txtLog.TabIndex = 2;
            //
            // pnlBottom
            //
            pnlBottom.BackColor = Color.FromArgb(240, 244, 250);
            pnlBottom.Controls.Add(btnOpenChat);
            pnlBottom.Controls.Add(lblHint);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 420);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(640, 60);
            pnlBottom.TabIndex = 3;
            //
            // btnOpenChat
            //
            btnOpenChat.BackColor = Color.FromArgb(52, 120, 200);
            btnOpenChat.FlatStyle = FlatStyle.Flat;
            btnOpenChat.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            btnOpenChat.ForeColor = Color.White;
            btnOpenChat.Location = new Point(16, 12);
            btnOpenChat.Name = "btnOpenChat";
            btnOpenChat.Size = new Size(170, 36);
            btnOpenChat.TabIndex = 0;
            btnOpenChat.Text = "💬 대화 창 열기";
            btnOpenChat.UseVisualStyleBackColor = false;
            btnOpenChat.Click += btnOpenChat_Click;
            //
            // lblHint
            //
            lblHint.AutoSize = true;
            lblHint.ForeColor = Color.DimGray;
            lblHint.Location = new Point(200, 21);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(330, 19);
            lblHint.TabIndex = 1;
            lblHint.Text = "대화 창을 2~3개 열어서 서로 이야기해 보세요";
            //
            // ChatServerForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(640, 480);
            Controls.Add(txtLog);
            Controls.Add(pnlUsers);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(560, 360);
            Name = "ChatServerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "17 사내 메신저 — 서버";
            FormClosing += ChatServerForm_FormClosing;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPort).EndInit();
            pnlUsers.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTop;
        private Label lblPort;
        private NumericUpDown nudPort;
        private Button btnStart;
        private Button btnStop;
        private Label lblState;
        private Panel pnlUsers;
        private ListBox lstUsers;
        private Label lblUsers;
        private TextBox txtLog;
        private Panel pnlBottom;
        private Button btnOpenChat;
        private Label lblHint;
    }
}
