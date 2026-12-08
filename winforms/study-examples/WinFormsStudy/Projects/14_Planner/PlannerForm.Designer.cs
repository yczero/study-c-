namespace WinFormsStudy.Projects
{
    partial class PlannerForm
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
            pnlLeft = new Panel();
            chkTray = new CheckBox();
            btnToday = new Button();
            lblMonthInfo = new Label();
            calMonth = new MonthCalendar();
            pnlRight = new Panel();
            clbSchedules = new CheckedListBox();
            pnlButtons = new Panel();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            txtMemo = new TextBox();
            lblDate = new Label();
            notifyIcon1 = new NotifyIcon(components);
            cmsTray = new ContextMenuStrip(components);
            mnuTrayOpen = new ToolStripMenuItem();
            mnuTrayExit = new ToolStripMenuItem();
            timerAlarm = new System.Windows.Forms.Timer(components);
            toolTip1 = new ToolTip(components);
            pnlLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlButtons.SuspendLayout();
            cmsTray.SuspendLayout();
            SuspendLayout();
            //
            // pnlLeft
            //
            pnlLeft.BackColor = Color.FromArgb(240, 244, 248);
            pnlLeft.Controls.Add(chkTray);
            pnlLeft.Controls.Add(btnToday);
            pnlLeft.Controls.Add(lblMonthInfo);
            pnlLeft.Controls.Add(calMonth);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(270, 540);
            pnlLeft.TabIndex = 0;
            //
            // calMonth
            //
            calMonth.Location = new Point(14, 14);
            calMonth.MaxSelectionCount = 1;
            calMonth.Name = "calMonth";
            calMonth.TabIndex = 0;
            toolTip1.SetToolTip(calMonth, "굵은 날짜 = 일정이 있는 날");
            calMonth.DateChanged += calMonth_DateChanged;
            //
            // lblMonthInfo
            //
            lblMonthInfo.AutoSize = true;
            lblMonthInfo.ForeColor = Color.DimGray;
            lblMonthInfo.Location = new Point(16, 200);
            lblMonthInfo.Name = "lblMonthInfo";
            lblMonthInfo.Size = new Size(170, 19);
            lblMonthInfo.TabIndex = 1;
            lblMonthInfo.Text = "이번 달 일정 0개";
            //
            // btnToday
            //
            btnToday.Location = new Point(14, 232);
            btnToday.Name = "btnToday";
            btnToday.Size = new Size(100, 32);
            btnToday.TabIndex = 2;
            btnToday.Text = "오늘로";
            toolTip1.SetToolTip(btnToday, "달력을 오늘 날짜로 돌려요");
            btnToday.UseVisualStyleBackColor = true;
            btnToday.Click += btnToday_Click;
            //
            // chkTray
            //
            chkTray.AutoSize = true;
            chkTray.Checked = true;
            chkTray.CheckState = CheckState.Checked;
            chkTray.Location = new Point(16, 280);
            chkTray.Name = "chkTray";
            chkTray.Size = new Size(170, 23);
            chkTray.TabIndex = 3;
            chkTray.Text = "최소화하면 트레이로";
            toolTip1.SetToolTip(chkTray, "작업 표시줄 오른쪽 아래(알림 영역)에 아이콘만 남겨요");
            chkTray.UseVisualStyleBackColor = true;
            //
            // pnlRight
            //
            pnlRight.Controls.Add(clbSchedules);
            pnlRight.Controls.Add(lblDate);
            pnlRight.Controls.Add(txtMemo);
            pnlRight.Controls.Add(pnlButtons);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(270, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(14);
            pnlRight.Size = new Size(590, 540);
            pnlRight.TabIndex = 1;
            //
            // lblDate
            //
            lblDate.Dock = DockStyle.Top;
            lblDate.Font = new Font("맑은 고딕", 16F, FontStyle.Bold);
            lblDate.Location = new Point(14, 14);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(562, 44);
            lblDate.TabIndex = 0;
            lblDate.Text = "12월 9일 (수)";
            //
            // clbSchedules
            //
            clbSchedules.CheckOnClick = true;
            clbSchedules.Dock = DockStyle.Fill;
            clbSchedules.Font = new Font("Segoe UI Emoji", 12F);
            clbSchedules.FormattingEnabled = true;
            clbSchedules.IntegralHeight = false;
            clbSchedules.Location = new Point(14, 58);
            clbSchedules.Name = "clbSchedules";
            clbSchedules.Size = new Size(562, 312);
            clbSchedules.TabIndex = 1;
            toolTip1.SetToolTip(clbSchedules, "체크하면 완료");
            clbSchedules.ItemCheck += clbSchedules_ItemCheck;
            clbSchedules.SelectedIndexChanged += clbSchedules_SelectedIndexChanged;
            //
            // txtMemo
            //
            txtMemo.BackColor = Color.FromArgb(250, 250, 240);
            txtMemo.Dock = DockStyle.Bottom;
            txtMemo.Location = new Point(14, 370);
            txtMemo.Multiline = true;
            txtMemo.Name = "txtMemo";
            txtMemo.PlaceholderText = "일정을 고르면 시간 · 알림 · 메모가 보여요";
            txtMemo.ReadOnly = true;
            txtMemo.Size = new Size(562, 104);
            txtMemo.TabIndex = 2;
            //
            // pnlButtons
            //
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Controls.Add(btnEdit);
            pnlButtons.Controls.Add(btnAdd);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(14, 474);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(562, 52);
            pnlButtons.TabIndex = 3;
            //
            // btnAdd
            //
            btnAdd.BackColor = Color.FromArgb(52, 120, 200);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(0, 12);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(130, 36);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+ 일정 추가";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            //
            // btnEdit
            //
            btnEdit.Location = new Point(138, 12);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(100, 36);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "수정";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            //
            // btnDelete
            //
            btnDelete.Location = new Point(246, 12);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 36);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "삭제";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // notifyIcon1
            //
            notifyIcon1.ContextMenuStrip = cmsTray;
            notifyIcon1.Text = "14 일정 관리";
            notifyIcon1.Visible = true;
            notifyIcon1.DoubleClick += notifyIcon1_DoubleClick;
            //
            // cmsTray
            //
            cmsTray.Items.AddRange(new ToolStripItem[] { mnuTrayOpen, mnuTrayExit });
            cmsTray.Name = "cmsTray";
            cmsTray.Size = new Size(110, 52);
            //
            // mnuTrayOpen
            //
            mnuTrayOpen.Name = "mnuTrayOpen";
            mnuTrayOpen.Size = new Size(109, 24);
            mnuTrayOpen.Text = "열기";
            mnuTrayOpen.Click += mnuTrayOpen_Click;
            //
            // mnuTrayExit
            //
            mnuTrayExit.Name = "mnuTrayExit";
            mnuTrayExit.Size = new Size(109, 24);
            mnuTrayExit.Text = "닫기";
            mnuTrayExit.Click += mnuTrayExit_Click;
            //
            // timerAlarm
            //
            timerAlarm.Interval = 10000;
            timerAlarm.Tick += timerAlarm_Tick;
            //
            // PlannerForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(860, 540);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(760, 480);
            Name = "PlannerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "14 일정 관리 + 알림 (미니 프로젝트)";
            FormClosed += PlannerForm_FormClosed;
            Resize += PlannerForm_Resize;
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            pnlRight.ResumeLayout(false);
            pnlRight.PerformLayout();
            pnlButtons.ResumeLayout(false);
            cmsTray.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLeft;
        private CheckBox chkTray;
        private Button btnToday;
        private Label lblMonthInfo;
        private MonthCalendar calMonth;
        private Panel pnlRight;
        private CheckedListBox clbSchedules;
        private Panel pnlButtons;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private TextBox txtMemo;
        private Label lblDate;
        private NotifyIcon notifyIcon1;
        private ContextMenuStrip cmsTray;
        private ToolStripMenuItem mnuTrayOpen;
        private ToolStripMenuItem mnuTrayExit;
        private System.Windows.Forms.Timer timerAlarm;
        private ToolTip toolTip1;
    }
}
