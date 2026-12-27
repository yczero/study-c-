namespace WinFormsStudy.Projects
{
    partial class HospitalForm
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
            splitMain = new SplitContainer();
            treeDoctors = new TreeView();
            tabMain = new TabControl();
            pageReception = new TabPage();
            pageExam = new TabPage();
            pageReservation = new TabPage();
            pageStats = new TabPage();
            toolStrip1 = new ToolStrip();
            tsbNew = new ToolStripButton();
            tsbCall = new ToolStripButton();
            tss1 = new ToolStripSeparator();
            tslFind = new ToolStripLabel();
            tstFind = new ToolStripTextBox();
            tss2 = new ToolStripSeparator();
            tsdBoard = new ToolStripDropDownButton();
            mniBoardWindow = new ToolStripMenuItem();
            mniBoardFull = new ToolStripMenuItem();
            mniBoardClose = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            mnuFile = new ToolStripMenuItem();
            mniBackup = new ToolStripMenuItem();
            mniRestore = new ToolStripMenuItem();
            mns1 = new ToolStripSeparator();
            mniSettings = new ToolStripMenuItem();
            mns2 = new ToolStripSeparator();
            mniExit = new ToolStripMenuItem();
            mnuWork = new ToolStripMenuItem();
            mniNew = new ToolStripMenuItem();
            mniCall = new ToolStripMenuItem();
            mnuView = new ToolStripMenuItem();
            mniTab1 = new ToolStripMenuItem();
            mniTab2 = new ToolStripMenuItem();
            mniTab3 = new ToolStripMenuItem();
            mniTab4 = new ToolStripMenuItem();
            mns3 = new ToolStripSeparator();
            mniTree = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblMessage = new ToolStripStatusLabel();
            lblProgress = new ToolStripStatusLabel();
            prgToday = new ToolStripProgressBar();
            lblClock = new ToolStripStatusLabel();
            imageList1 = new ImageList(components);
            timer1 = new System.Windows.Forms.Timer(components);
            notifyIcon1 = new NotifyIcon(components);
            dlgSave = new SaveFileDialog();
            dlgOpen = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            tabMain.SuspendLayout();
            pageReception.SuspendLayout();
            pageExam.SuspendLayout();
            pageReservation.SuspendLayout();
            pageStats.SuspendLayout();
            toolStrip1.SuspendLayout();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // splitMain
            //
            splitMain.Panel1.Controls.Add(treeDoctors);
            splitMain.Panel2.Controls.Add(tabMain);
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 54);
            splitMain.Size = new Size(1200, 750);
            splitMain.FixedPanel = FixedPanel.Panel1;
            splitMain.Panel1MinSize = 150;
            splitMain.SplitterDistance = 200;
            splitMain.Name = "splitMain";
            splitMain.TabIndex = 0;
            //
            // treeDoctors
            //
            treeDoctors.Dock = DockStyle.Fill;
            treeDoctors.BorderStyle = BorderStyle.None;
            treeDoctors.HideSelection = false;
            treeDoctors.ImageList = imageList1;
            treeDoctors.ItemHeight = 28;
            treeDoctors.ShowLines = false;
            treeDoctors.Name = "treeDoctors";
            treeDoctors.TabIndex = 0;
            treeDoctors.AfterSelect += treeDoctors_AfterSelect;
            //
            // tabMain
            //
            tabMain.Controls.Add(pageReception);
            tabMain.Controls.Add(pageExam);
            tabMain.Controls.Add(pageReservation);
            tabMain.Controls.Add(pageStats);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Name = "tabMain";
            tabMain.TabIndex = 1;
            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            //
            // pageReception
            //
            pageReception.Name = "pageReception";
            pageReception.TabIndex = 0;
            pageReception.Text = "접수";
            //
            // pageExam
            //
            pageExam.Name = "pageExam";
            pageExam.TabIndex = 1;
            pageExam.Text = "진료";
            //
            // pageReservation
            //
            pageReservation.Name = "pageReservation";
            pageReservation.TabIndex = 2;
            pageReservation.Text = "예약";
            //
            // pageStats
            //
            pageStats.Name = "pageStats";
            pageStats.TabIndex = 3;
            pageStats.Text = "통계";
            //
            // toolStrip1
            //
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbNew, tsbCall, tss1, tslFind, tstFind, tss2, tsdBoard });
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.Padding = new Padding(6, 2, 6, 2);
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Size = new Size(1200, 30);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.TabIndex = 1;
            //
            // tsbNew
            //
            tsbNew.ToolTipText = "접수 탭을 열고 빈 칸으로 만들어요 (Ctrl+N)";
            tsbNew.Name = "tsbNew";
            tsbNew.Text = "＋ 새 환자";
            tsbNew.Click += tsbNew_Click;
            //
            // tsbCall
            //
            tsbCall.ToolTipText = "왼쪽에서 고른 의사의 다음 환자를 불러요 (F5)";
            tsbCall.Name = "tsbCall";
            tsbCall.Text = "▶ 다음 환자";
            tsbCall.Click += tsbCall_Click;
            //
            // tss1
            //
            tss1.Name = "tss1";
            //
            // tslFind
            //
            tslFind.Name = "tslFind";
            tslFind.Text = "환자 찾기";
            //
            // tstFind
            //
            tstFind.AutoSize = false;
            tstFind.Size = new Size(170, 27);
            tstFind.ToolTipText = "이름이나 전화번호 일부";
            tstFind.Name = "tstFind";
            tstFind.TextChanged += tstFind_TextChanged;
            //
            // tss2
            //
            tss2.Name = "tss2";
            //
            // tsdBoard
            //
            tsdBoard.DropDownItems.AddRange(new ToolStripItem[] { mniBoardWindow, mniBoardFull, mniBoardClose });
            tsdBoard.Name = "tsdBoard";
            tsdBoard.Text = "전광판";
            //
            // mniBoardWindow
            //
            mniBoardWindow.Name = "mniBoardWindow";
            mniBoardWindow.Text = "창으로 보기";
            mniBoardWindow.Click += mniBoardWindow_Click;
            //
            // mniBoardFull
            //
            mniBoardFull.Name = "mniBoardFull";
            mniBoardFull.Text = "전체 화면으로 보기 (Esc로 나오기)";
            mniBoardFull.Click += mniBoardFull_Click;
            //
            // mniBoardClose
            //
            mniBoardClose.Name = "mniBoardClose";
            mniBoardClose.Text = "닫기";
            mniBoardClose.Click += mniBoardClose_Click;
            //
            // menuStrip1
            //
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuFile, mnuWork, mnuView });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Size = new Size(1200, 28);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.TabIndex = 2;
            //
            // mnuFile
            //
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mniBackup, mniRestore, mns1, mniSettings, mns2, mniExit });
            mnuFile.Name = "mnuFile";
            mnuFile.Text = "파일(&F)";
            //
            // mniBackup
            //
            mniBackup.ShortcutKeys = Keys.Control | Keys.S;
            mniBackup.Name = "mniBackup";
            mniBackup.Text = "백업 저장(&S)…";
            mniBackup.Click += mniBackup_Click;
            //
            // mniRestore
            //
            mniRestore.ShortcutKeys = Keys.Control | Keys.O;
            mniRestore.Name = "mniRestore";
            mniRestore.Text = "백업 불러오기(&O)…";
            mniRestore.Click += mniRestore_Click;
            //
            // mns1
            //
            mns1.Name = "mns1";
            //
            // mniSettings
            //
            mniSettings.Name = "mniSettings";
            mniSettings.Text = "설정(&P)…";
            mniSettings.Click += mniSettings_Click;
            //
            // mns2
            //
            mns2.Name = "mns2";
            //
            // mniExit
            //
            mniExit.Name = "mniExit";
            mniExit.Text = "끝내기(&X)";
            mniExit.Click += mniExit_Click;
            //
            // mnuWork
            //
            mnuWork.DropDownItems.AddRange(new ToolStripItem[] { mniNew, mniCall });
            mnuWork.Name = "mnuWork";
            mnuWork.Text = "업무(&W)";
            //
            // mniNew
            //
            mniNew.ShortcutKeys = Keys.Control | Keys.N;
            mniNew.Name = "mniNew";
            mniNew.Text = "새 환자(&N)";
            mniNew.Click += tsbNew_Click;
            //
            // mniCall
            //
            mniCall.ShortcutKeys = Keys.F5;
            mniCall.Name = "mniCall";
            mniCall.Text = "다음 환자 부르기(&C)";
            mniCall.Click += tsbCall_Click;
            //
            // mnuView
            //
            mnuView.DropDownItems.AddRange(new ToolStripItem[] { mniTab1, mniTab2, mniTab3, mniTab4, mns3, mniTree });
            mnuView.Name = "mnuView";
            mnuView.Text = "보기(&V)";
            //
            // mniTab1
            //
            mniTab1.ShortcutKeys = Keys.Control | Keys.D1;
            mniTab1.Name = "mniTab1";
            mniTab1.Text = "접수";
            mniTab1.Click += mniTab_Click;
            //
            // mniTab2
            //
            mniTab2.ShortcutKeys = Keys.Control | Keys.D2;
            mniTab2.Name = "mniTab2";
            mniTab2.Text = "진료";
            mniTab2.Click += mniTab_Click;
            //
            // mniTab3
            //
            mniTab3.ShortcutKeys = Keys.Control | Keys.D3;
            mniTab3.Name = "mniTab3";
            mniTab3.Text = "예약";
            mniTab3.Click += mniTab_Click;
            //
            // mniTab4
            //
            mniTab4.ShortcutKeys = Keys.Control | Keys.D4;
            mniTab4.Name = "mniTab4";
            mniTab4.Text = "통계";
            mniTab4.Click += mniTab_Click;
            //
            // mns3
            //
            mns3.Name = "mns3";
            //
            // mniTree
            //
            mniTree.Name = "mniTree";
            mniTree.Text = "의사 목록 보이기";
            mniTree.Click += mniTree_Click;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblMessage, lblProgress, prgToday, lblClock });
            statusStrip1.Location = new Point(0, 804);
            statusStrip1.Size = new Size(1200, 26);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.TabIndex = 3;
            //
            // lblMessage
            //
            lblMessage.Spring = true;
            lblMessage.TextAlign = ContentAlignment.MiddleLeft;
            lblMessage.Name = "lblMessage";
            lblMessage.Text = "준비됐어요.";
            //
            // lblProgress
            //
            lblProgress.Name = "lblProgress";
            lblProgress.Text = "오늘 0 / 0";
            //
            // prgToday
            //
            prgToday.Size = new Size(140, 20);
            prgToday.Name = "prgToday";
            //
            // lblClock
            //
            lblClock.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblClock.Name = "lblClock";
            lblClock.Text = "00:00:00";
            //
            // imageList1
            //
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            //
            // timer1
            //
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            //
            // notifyIcon1
            //
            notifyIcon1.Visible = true;
            notifyIcon1.Text = "동네 병원 프로그램";
            notifyIcon1.BalloonTipClicked += notifyIcon1_BalloonTipClicked;
            //
            // dlgSave
            //
            dlgSave.DefaultExt = "json";
            dlgSave.Filter = "병원 백업 (*.json)|*.json";
            dlgSave.Title = "백업 저장";
            //
            // dlgOpen
            //
            dlgOpen.Filter = "병원 백업 (*.json)|*.json";
            dlgOpen.Title = "백업 불러오기";
            //
            // HospitalForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1200, 830);
            Controls.Add(splitMain);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);
            Font = new Font("맑은 고딕", 10F);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(1160, 800);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "HospitalForm";
            Text = "26 동네 병원 프로그램";
            FormClosing += HospitalForm_FormClosing;
            Load += HospitalForm_Load;
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            splitMain.ResumeLayout(false);
            tabMain.ResumeLayout(false);
            tabMain.PerformLayout();
            pageReception.ResumeLayout(false);
            pageReception.PerformLayout();
            pageExam.ResumeLayout(false);
            pageExam.PerformLayout();
            pageReservation.ResumeLayout(false);
            pageReservation.PerformLayout();
            pageStats.ResumeLayout(false);
            pageStats.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private SplitContainer splitMain;
        private TreeView treeDoctors;
        private TabControl tabMain;
        private TabPage pageReception;
        private TabPage pageExam;
        private TabPage pageReservation;
        private TabPage pageStats;
        private ToolStrip toolStrip1;
        private ToolStripButton tsbNew;
        private ToolStripButton tsbCall;
        private ToolStripSeparator tss1;
        private ToolStripLabel tslFind;
        private ToolStripTextBox tstFind;
        private ToolStripSeparator tss2;
        private ToolStripDropDownButton tsdBoard;
        private ToolStripMenuItem mniBoardWindow;
        private ToolStripMenuItem mniBoardFull;
        private ToolStripMenuItem mniBoardClose;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuFile;
        private ToolStripMenuItem mniBackup;
        private ToolStripMenuItem mniRestore;
        private ToolStripSeparator mns1;
        private ToolStripMenuItem mniSettings;
        private ToolStripSeparator mns2;
        private ToolStripMenuItem mniExit;
        private ToolStripMenuItem mnuWork;
        private ToolStripMenuItem mniNew;
        private ToolStripMenuItem mniCall;
        private ToolStripMenuItem mnuView;
        private ToolStripMenuItem mniTab1;
        private ToolStripMenuItem mniTab2;
        private ToolStripMenuItem mniTab3;
        private ToolStripMenuItem mniTab4;
        private ToolStripSeparator mns3;
        private ToolStripMenuItem mniTree;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblMessage;
        private ToolStripStatusLabel lblProgress;
        private ToolStripProgressBar prgToday;
        private ToolStripStatusLabel lblClock;
        private ImageList imageList1;
        private System.Windows.Forms.Timer timer1;
        private NotifyIcon notifyIcon1;
        private SaveFileDialog dlgSave;
        private OpenFileDialog dlgOpen;
    }
}
