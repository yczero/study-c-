namespace WinFormsStudy.Projects
{
    partial class RoomBookingForm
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
            toolStrip1 = new ToolStrip();
            btnPrevWeek = new ToolStripButton();
            btnThisWeek = new ToolStripButton();
            btnNextWeek = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            lblWeek = new ToolStripLabel();
            toolStripSeparator2 = new ToolStripSeparator();
            btnNew = new ToolStripButton();
            flpDays = new FlowLayoutPanel();
            rdoMon = new RadioButton();
            rdoTue = new RadioButton();
            rdoWed = new RadioButton();
            rdoThu = new RadioButton();
            rdoFri = new RadioButton();
            grid = new BookingGrid();
            pnlSide = new Panel();
            grpDetail = new GroupBox();
            lblDetail = new Label();
            pnlDetailButtons = new Panel();
            btnEdit = new Button();
            btnDelete = new Button();
            lstDay = new ListBox();
            lblDayTitle = new Label();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblWeekCount = new ToolStripStatusLabel();
            toolStrip1.SuspendLayout();
            flpDays.SuspendLayout();
            pnlSide.SuspendLayout();
            grpDetail.SuspendLayout();
            pnlDetailButtons.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // toolStrip1
            //
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnPrevWeek, btnThisWeek, btnNextWeek, toolStripSeparator1, lblWeek, toolStripSeparator2, btnNew });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(8, 4, 8, 4);
            toolStrip1.Size = new Size(1040, 35);
            toolStrip1.TabIndex = 0;
            //
            // btnPrevWeek
            //
            btnPrevWeek.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnPrevWeek.Name = "btnPrevWeek";
            btnPrevWeek.Size = new Size(72, 24);
            btnPrevWeek.Text = "◀ 이전 주";
            btnPrevWeek.Click += btnPrevWeek_Click;
            //
            // btnThisWeek
            //
            btnThisWeek.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnThisWeek.Name = "btnThisWeek";
            btnThisWeek.Size = new Size(52, 24);
            btnThisWeek.Text = "이번 주";
            btnThisWeek.Click += btnThisWeek_Click;
            //
            // btnNextWeek
            //
            btnNextWeek.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnNextWeek.Name = "btnNextWeek";
            btnNextWeek.Size = new Size(72, 24);
            btnNextWeek.Text = "다음 주 ▶";
            btnNextWeek.Click += btnNextWeek_Click;
            //
            // toolStripSeparator1
            //
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 27);
            //
            // lblWeek
            //
            lblWeek.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            lblWeek.Name = "lblWeek";
            lblWeek.Size = new Size(230, 24);
            lblWeek.Text = "2026년 1월 1일 ~ 1월 5일";
            //
            // toolStripSeparator2
            //
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 27);
            //
            // btnNew
            //
            btnNew.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnNew.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            btnNew.ForeColor = Color.FromArgb(52, 120, 200);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(76, 24);
            btnNew.Text = "+ 새 예약";
            btnNew.Click += btnNew_Click;
            //
            // flpDays
            //
            flpDays.BackColor = Color.FromArgb(240, 244, 250);
            flpDays.Controls.Add(rdoMon);
            flpDays.Controls.Add(rdoTue);
            flpDays.Controls.Add(rdoWed);
            flpDays.Controls.Add(rdoThu);
            flpDays.Controls.Add(rdoFri);
            flpDays.Dock = DockStyle.Top;
            flpDays.Location = new Point(0, 35);
            flpDays.Name = "flpDays";
            flpDays.Padding = new Padding(8, 6, 8, 6);
            flpDays.Size = new Size(1040, 66);
            flpDays.TabIndex = 1;
            //
            // rdoMon
            //
            rdoMon.Appearance = Appearance.Button;
            rdoMon.FlatAppearance.CheckedBackColor = Color.FromArgb(210, 226, 248);
            rdoMon.FlatStyle = FlatStyle.Flat;
            rdoMon.Location = new Point(11, 9);
            rdoMon.Name = "rdoMon";
            rdoMon.Size = new Size(170, 48);
            rdoMon.TabIndex = 0;
            rdoMon.Text = "월  1/1\n예약 0건";
            rdoMon.TextAlign = ContentAlignment.MiddleCenter;
            rdoMon.UseVisualStyleBackColor = true;
            rdoMon.CheckedChanged += Day_CheckedChanged;
            //
            // rdoTue
            //
            rdoTue.Appearance = Appearance.Button;
            rdoTue.FlatAppearance.CheckedBackColor = Color.FromArgb(210, 226, 248);
            rdoTue.FlatStyle = FlatStyle.Flat;
            rdoTue.Location = new Point(187, 9);
            rdoTue.Name = "rdoTue";
            rdoTue.Size = new Size(170, 48);
            rdoTue.TabIndex = 1;
            rdoTue.Text = "화  1/1\n예약 0건";
            rdoTue.TextAlign = ContentAlignment.MiddleCenter;
            rdoTue.UseVisualStyleBackColor = true;
            rdoTue.CheckedChanged += Day_CheckedChanged;
            //
            // rdoWed
            //
            rdoWed.Appearance = Appearance.Button;
            rdoWed.FlatAppearance.CheckedBackColor = Color.FromArgb(210, 226, 248);
            rdoWed.FlatStyle = FlatStyle.Flat;
            rdoWed.Location = new Point(363, 9);
            rdoWed.Name = "rdoWed";
            rdoWed.Size = new Size(170, 48);
            rdoWed.TabIndex = 2;
            rdoWed.Text = "수  1/1\n예약 0건";
            rdoWed.TextAlign = ContentAlignment.MiddleCenter;
            rdoWed.UseVisualStyleBackColor = true;
            rdoWed.CheckedChanged += Day_CheckedChanged;
            //
            // rdoThu
            //
            rdoThu.Appearance = Appearance.Button;
            rdoThu.FlatAppearance.CheckedBackColor = Color.FromArgb(210, 226, 248);
            rdoThu.FlatStyle = FlatStyle.Flat;
            rdoThu.Location = new Point(539, 9);
            rdoThu.Name = "rdoThu";
            rdoThu.Size = new Size(170, 48);
            rdoThu.TabIndex = 3;
            rdoThu.Text = "목  1/1\n예약 0건";
            rdoThu.TextAlign = ContentAlignment.MiddleCenter;
            rdoThu.UseVisualStyleBackColor = true;
            rdoThu.CheckedChanged += Day_CheckedChanged;
            //
            // rdoFri
            //
            rdoFri.Appearance = Appearance.Button;
            rdoFri.FlatAppearance.CheckedBackColor = Color.FromArgb(210, 226, 248);
            rdoFri.FlatStyle = FlatStyle.Flat;
            rdoFri.Location = new Point(715, 9);
            rdoFri.Name = "rdoFri";
            rdoFri.Size = new Size(170, 48);
            rdoFri.TabIndex = 4;
            rdoFri.Text = "금  1/1\n예약 0건";
            rdoFri.TextAlign = ContentAlignment.MiddleCenter;
            rdoFri.UseVisualStyleBackColor = true;
            rdoFri.CheckedChanged += Day_CheckedChanged;
            //
            // grid
            //
            grid.Dock = DockStyle.Fill;
            grid.Font = new Font("맑은 고딕", 9F);
            grid.Location = new Point(0, 101);
            grid.Name = "grid";
            grid.Size = new Size(770, 535);
            grid.TabIndex = 2;
            grid.SelectedBookingChanged += grid_SelectedBookingChanged;
            grid.BookingDoubleClicked += grid_BookingDoubleClicked;
            grid.BookingRequested += grid_BookingRequested;
            //
            // pnlSide
            //
            pnlSide.Controls.Add(grpDetail);
            pnlSide.Controls.Add(lstDay);
            pnlSide.Controls.Add(lblDayTitle);
            pnlSide.Dock = DockStyle.Right;
            pnlSide.Location = new Point(770, 101);
            pnlSide.Name = "pnlSide";
            pnlSide.Padding = new Padding(10, 6, 10, 10);
            pnlSide.Size = new Size(270, 535);
            pnlSide.TabIndex = 3;
            //
            // grpDetail
            //
            grpDetail.Controls.Add(lblDetail);
            grpDetail.Controls.Add(pnlDetailButtons);
            grpDetail.Dock = DockStyle.Fill;
            grpDetail.Location = new Point(10, 276);
            grpDetail.Name = "grpDetail";
            grpDetail.Padding = new Padding(10, 6, 10, 6);
            grpDetail.Size = new Size(250, 249);
            grpDetail.TabIndex = 2;
            grpDetail.TabStop = false;
            grpDetail.Text = "선택한 예약";
            //
            // lblDetail
            //
            lblDetail.Dock = DockStyle.Fill;
            lblDetail.Location = new Point(10, 24);
            lblDetail.Name = "lblDetail";
            lblDetail.Size = new Size(230, 173);
            lblDetail.TabIndex = 0;
            lblDetail.Text = "예약을 고르세요.";
            //
            // pnlDetailButtons
            //
            pnlDetailButtons.Controls.Add(btnEdit);
            pnlDetailButtons.Controls.Add(btnDelete);
            pnlDetailButtons.Dock = DockStyle.Bottom;
            pnlDetailButtons.Location = new Point(10, 197);
            pnlDetailButtons.Name = "pnlDetailButtons";
            pnlDetailButtons.Size = new Size(230, 46);
            pnlDetailButtons.TabIndex = 1;
            //
            // btnEdit
            //
            btnEdit.Location = new Point(0, 6);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 36);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "수정";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            //
            // btnDelete
            //
            btnDelete.Location = new Point(120, 6);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 36);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "삭제 (Del)";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // lstDay
            //
            lstDay.Dock = DockStyle.Top;
            lstDay.IntegralHeight = false;
            lstDay.ItemHeight = 17;
            lstDay.Location = new Point(10, 36);
            lstDay.Name = "lstDay";
            lstDay.Size = new Size(250, 230);
            lstDay.TabIndex = 1;
            lstDay.SelectedIndexChanged += lstDay_SelectedIndexChanged;
            //
            // lblDayTitle
            //
            lblDayTitle.Dock = DockStyle.Top;
            lblDayTitle.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            lblDayTitle.Location = new Point(10, 6);
            lblDayTitle.Name = "lblDayTitle";
            lblDayTitle.Size = new Size(250, 30);
            lblDayTitle.TabIndex = 0;
            lblDayTitle.Text = "1월 1일 (월) 예약";
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, lblWeekCount });
            statusStrip1.Location = new Point(0, 636);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1040, 24);
            statusStrip1.TabIndex = 4;
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(900, 19);
            lblStatus.Spring = true;
            lblStatus.Text = "빈 칸을 마우스로 위아래로 끌면 새 예약을 만들 수 있어요.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblWeekCount
            //
            lblWeekCount.Name = "lblWeekCount";
            lblWeekCount.Size = new Size(110, 19);
            lblWeekCount.Text = "이번 주 예약 0건";
            //
            // RoomBookingForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1040, 660);
            Controls.Add(grid);
            Controls.Add(pnlSide);
            Controls.Add(flpDays);
            Controls.Add(toolStrip1);
            Controls.Add(statusStrip1);
            Font = new Font("맑은 고딕", 10F);
            KeyPreview = true;
            MinimumSize = new Size(900, 560);
            Name = "RoomBookingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "16 회의실 예약 시간표";
            KeyDown += RoomBookingForm_KeyDown;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            flpDays.ResumeLayout(false);
            pnlSide.ResumeLayout(false);
            grpDetail.ResumeLayout(false);
            pnlDetailButtons.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton btnPrevWeek;
        private ToolStripButton btnThisWeek;
        private ToolStripButton btnNextWeek;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripLabel lblWeek;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton btnNew;
        private FlowLayoutPanel flpDays;
        private RadioButton rdoMon;
        private RadioButton rdoTue;
        private RadioButton rdoWed;
        private RadioButton rdoThu;
        private RadioButton rdoFri;
        private BookingGrid grid;
        private Panel pnlSide;
        private GroupBox grpDetail;
        private Label lblDetail;
        private Panel pnlDetailButtons;
        private Button btnEdit;
        private Button btnDelete;
        private ListBox lstDay;
        private Label lblDayTitle;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblWeekCount;
    }
}
