namespace WinFormsStudy.Projects
{
    partial class PomodoroForm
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
            toolStrip1 = new ToolStrip();
            btnSettings = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            btnTopMost = new ToolStripButton();
            pnlTimer = new Panel();
            lblMode = new Label();
            ringView = new RingView();
            btnStart = new Button();
            btnReset = new Button();
            btnSkip = new Button();
            txtTask = new TextBox();
            lblCycle = new Label();
            lblNext = new Label();
            pnlStats = new Panel();
            lblTodayTitle = new Label();
            lblToday = new Label();
            lvHistory = new ListView();
            colStart = new ColumnHeader();
            colEnd = new ColumnHeader();
            colTask = new ColumnHeader();
            colMinutes = new ColumnHeader();
            lblWeekTitle = new Label();
            weekChart = new WeekChartView();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            notifyIcon1 = new NotifyIcon(components);
            cmsTray = new ContextMenuStrip(components);
            mnuTrayToggle = new ToolStripMenuItem();
            mnuTrayOpen = new ToolStripMenuItem();
            mnuTraySep = new ToolStripSeparator();
            mnuTrayExit = new ToolStripMenuItem();
            timer1 = new System.Windows.Forms.Timer(components);
            toolTip1 = new ToolTip(components);
            toolStrip1.SuspendLayout();
            pnlTimer.SuspendLayout();
            pnlStats.SuspendLayout();
            statusStrip1.SuspendLayout();
            cmsTray.SuspendLayout();
            SuspendLayout();
            //
            // toolStrip1
            //
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnSettings, toolStripSeparator1, btnTopMost });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(8, 4, 8, 4);
            toolStrip1.Size = new Size(820, 38);
            toolStrip1.TabIndex = 0;
            //
            // btnSettings
            //
            btnSettings.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(60, 27);
            btnSettings.Text = "⚙ 설정";
            btnSettings.Click += btnSettings_Click;
            //
            // toolStripSeparator1
            //
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 30);
            //
            // btnTopMost
            //
            btnTopMost.CheckOnClick = true;
            btnTopMost.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnTopMost.Name = "btnTopMost";
            btnTopMost.Size = new Size(80, 27);
            btnTopMost.Text = "📌 항상 위";
            btnTopMost.ToolTipText = "다른 창보다 늘 위에 띄우기";
            btnTopMost.CheckedChanged += btnTopMost_CheckedChanged;
            //
            // pnlTimer
            //
            pnlTimer.BackColor = Color.White;
            pnlTimer.Controls.Add(lblMode);
            pnlTimer.Controls.Add(ringView);
            pnlTimer.Controls.Add(btnStart);
            pnlTimer.Controls.Add(btnReset);
            pnlTimer.Controls.Add(btnSkip);
            pnlTimer.Controls.Add(txtTask);
            pnlTimer.Controls.Add(lblCycle);
            pnlTimer.Controls.Add(lblNext);
            pnlTimer.Dock = DockStyle.Left;
            pnlTimer.Location = new Point(0, 38);
            pnlTimer.Name = "pnlTimer";
            pnlTimer.Size = new Size(400, 478);
            pnlTimer.TabIndex = 1;
            //
            // lblMode
            //
            lblMode.BackColor = Color.FromArgb(231, 76, 60);
            lblMode.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblMode.ForeColor = Color.White;
            lblMode.Location = new Point(145, 16);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(110, 28);
            lblMode.TabIndex = 0;
            lblMode.Text = "집중";
            lblMode.TextAlign = ContentAlignment.MiddleCenter;
            //
            // ringView
            //
            ringView.Location = new Point(70, 52);
            ringView.Name = "ringView";
            ringView.Size = new Size(260, 260);
            ringView.TabIndex = 1;
            ringView.TabStop = false;
            //
            // btnStart
            //
            btnStart.BackColor = Color.FromArgb(231, 76, 60);
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(60, 326);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(140, 44);
            btnStart.TabIndex = 2;
            btnStart.Text = "▶ 시작";
            toolTip1.SetToolTip(btnStart, "시작 / 일시정지 (스페이스)");
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            //
            // btnReset
            //
            btnReset.Font = new Font("맑은 고딕", 12F);
            btnReset.Location = new Point(208, 326);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(62, 44);
            btnReset.TabIndex = 3;
            btnReset.Text = "↺";
            toolTip1.SetToolTip(btnReset, "지금 것을 처음부터");
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            //
            // btnSkip
            //
            btnSkip.Font = new Font("맑은 고딕", 12F);
            btnSkip.Location = new Point(278, 326);
            btnSkip.Name = "btnSkip";
            btnSkip.Size = new Size(62, 44);
            btnSkip.TabIndex = 4;
            btnSkip.Text = "⏭";
            toolTip1.SetToolTip(btnSkip, "건너뛰고 다음 모드로 (기록 안 남음)");
            btnSkip.UseVisualStyleBackColor = true;
            btnSkip.Click += btnSkip_Click;
            //
            // txtTask
            //
            txtTask.Location = new Point(60, 386);
            txtTask.Name = "txtTask";
            txtTask.PlaceholderText = "지금 하는 일 (예: 영어 단어 외우기)";
            txtTask.Size = new Size(280, 25);
            txtTask.TabIndex = 5;
            //
            // lblCycle
            //
            lblCycle.Font = new Font("맑은 고딕", 10F);
            lblCycle.ForeColor = Color.FromArgb(64, 64, 64);
            lblCycle.Location = new Point(60, 422);
            lblCycle.Name = "lblCycle";
            lblCycle.Size = new Size(280, 24);
            lblCycle.TabIndex = 6;
            lblCycle.Text = "○○○○   이번 묶음 0/4";
            lblCycle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblNext
            //
            lblNext.ForeColor = Color.Gray;
            lblNext.Location = new Point(60, 448);
            lblNext.Name = "lblNext";
            lblNext.Size = new Size(280, 22);
            lblNext.TabIndex = 7;
            lblNext.Text = "다음: 짧은 휴식 5분";
            lblNext.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlStats
            //
            pnlStats.Controls.Add(lblTodayTitle);
            pnlStats.Controls.Add(lblToday);
            pnlStats.Controls.Add(lvHistory);
            pnlStats.Controls.Add(lblWeekTitle);
            pnlStats.Controls.Add(weekChart);
            pnlStats.Dock = DockStyle.Fill;
            pnlStats.Location = new Point(400, 38);
            pnlStats.Name = "pnlStats";
            pnlStats.Size = new Size(420, 478);
            pnlStats.TabIndex = 2;
            //
            // lblTodayTitle
            //
            lblTodayTitle.AutoSize = true;
            lblTodayTitle.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            lblTodayTitle.Location = new Point(14, 12);
            lblTodayTitle.Name = "lblTodayTitle";
            lblTodayTitle.Size = new Size(40, 20);
            lblTodayTitle.TabIndex = 0;
            lblTodayTitle.Text = "오늘";
            //
            // lblToday
            //
            lblToday.Font = new Font("맑은 고딕", 15F, FontStyle.Bold);
            lblToday.ForeColor = Color.FromArgb(231, 76, 60);
            lblToday.Location = new Point(12, 34);
            lblToday.Name = "lblToday";
            lblToday.Size = new Size(390, 34);
            lblToday.TabIndex = 1;
            lblToday.Text = "집중 0분 · 0번";
            //
            // lvHistory
            //
            lvHistory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lvHistory.Columns.AddRange(new ColumnHeader[] { colStart, colEnd, colTask, colMinutes });
            lvHistory.FullRowSelect = true;
            lvHistory.GridLines = true;
            lvHistory.Location = new Point(14, 74);
            lvHistory.Name = "lvHistory";
            lvHistory.Size = new Size(392, 190);
            lvHistory.TabIndex = 2;
            lvHistory.UseCompatibleStateImageBehavior = false;
            lvHistory.View = View.Details;
            lvHistory.KeyDown += lvHistory_KeyDown;
            //
            // colStart
            //
            colStart.Text = "시작";
            colStart.Width = 64;
            //
            // colEnd
            //
            colEnd.Text = "끝";
            colEnd.Width = 64;
            //
            // colTask
            //
            colTask.Text = "할 일";
            colTask.Width = 200;
            //
            // colMinutes
            //
            colMinutes.Text = "분";
            colMinutes.TextAlign = HorizontalAlignment.Right;
            colMinutes.Width = 50;
            //
            // lblWeekTitle
            //
            lblWeekTitle.AutoSize = true;
            lblWeekTitle.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            lblWeekTitle.Location = new Point(14, 278);
            lblWeekTitle.Name = "lblWeekTitle";
            lblWeekTitle.Size = new Size(70, 20);
            lblWeekTitle.TabIndex = 3;
            lblWeekTitle.Text = "최근 7일";
            //
            // weekChart
            //
            weekChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            weekChart.Location = new Point(14, 304);
            weekChart.Name = "weekChart";
            weekChart.Size = new Size(392, 164);
            weekChart.TabIndex = 4;
            weekChart.TabStop = false;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip1.Location = new Point(0, 516);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(820, 24);
            statusStrip1.TabIndex = 3;
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(805, 19);
            lblStatus.Spring = true;
            lblStatus.Text = "스페이스로 시작 · 일시정지. 최소화하면 트레이로 들어가요.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // notifyIcon1
            //
            notifyIcon1.ContextMenuStrip = cmsTray;
            notifyIcon1.Text = "뽀모도로";
            notifyIcon1.Visible = true;
            notifyIcon1.DoubleClick += notifyIcon1_DoubleClick;
            //
            // cmsTray
            //
            cmsTray.Items.AddRange(new ToolStripItem[] { mnuTrayToggle, mnuTrayOpen, mnuTraySep, mnuTrayExit });
            cmsTray.Name = "cmsTray";
            cmsTray.Size = new Size(150, 88);
            //
            // mnuTrayToggle
            //
            mnuTrayToggle.Font = new Font("맑은 고딕", 9F, FontStyle.Bold);
            mnuTrayToggle.Name = "mnuTrayToggle";
            mnuTrayToggle.Size = new Size(150, 26);
            mnuTrayToggle.Text = "▶ 시작";
            mnuTrayToggle.Click += mnuTrayToggle_Click;
            //
            // mnuTrayOpen
            //
            mnuTrayOpen.Name = "mnuTrayOpen";
            mnuTrayOpen.Size = new Size(150, 26);
            mnuTrayOpen.Text = "창 열기";
            mnuTrayOpen.Click += mnuTrayOpen_Click;
            //
            // mnuTraySep
            //
            mnuTraySep.Name = "mnuTraySep";
            mnuTraySep.Size = new Size(147, 6);
            //
            // mnuTrayExit
            //
            mnuTrayExit.Name = "mnuTrayExit";
            mnuTrayExit.Size = new Size(150, 26);
            mnuTrayExit.Text = "끝내기";
            mnuTrayExit.Click += mnuTrayExit_Click;
            //
            // timer1
            //
            timer1.Interval = 250;
            timer1.Tick += timer1_Tick;
            //
            // PomodoroForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(820, 540);
            Controls.Add(pnlStats);
            Controls.Add(pnlTimer);
            Controls.Add(toolStrip1);
            Controls.Add(statusStrip1);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(760, 560);
            Name = "PomodoroForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "22 뽀모도로 타이머";
            FormClosed += PomodoroForm_FormClosed;
            Resize += PomodoroForm_Resize;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            pnlTimer.ResumeLayout(false);
            pnlTimer.PerformLayout();
            pnlStats.ResumeLayout(false);
            pnlStats.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            cmsTray.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton btnSettings;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton btnTopMost;
        private Panel pnlTimer;
        private Label lblMode;
        private RingView ringView;
        private Button btnStart;
        private Button btnReset;
        private Button btnSkip;
        private TextBox txtTask;
        private Label lblCycle;
        private Label lblNext;
        private Panel pnlStats;
        private Label lblTodayTitle;
        private Label lblToday;
        private ListView lvHistory;
        private ColumnHeader colStart;
        private ColumnHeader colEnd;
        private ColumnHeader colTask;
        private ColumnHeader colMinutes;
        private Label lblWeekTitle;
        private WeekChartView weekChart;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private NotifyIcon notifyIcon1;
        private ContextMenuStrip cmsTray;
        private ToolStripMenuItem mnuTrayToggle;
        private ToolStripMenuItem mnuTrayOpen;
        private ToolStripSeparator mnuTraySep;
        private ToolStripMenuItem mnuTrayExit;
        private System.Windows.Forms.Timer timer1;
        private ToolTip toolTip1;
    }
}
