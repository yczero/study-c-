namespace WinFormsStudy.Projects
{
    partial class ReservationView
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
            calDays = new MonthCalendar();
            grpNew = new GroupBox();
            lblDay = new Label();
            lblPatient = new Label();
            cboPatient = new ComboBox();
            lblDoctor = new Label();
            cboDoctor = new ComboBox();
            lblTime = new Label();
            dtpTime = new DateTimePicker();
            lblLength = new Label();
            dudLength = new DomainUpDown();
            btnReserve = new Button();
            lblHint = new Label();
            lblList = new Label();
            lvReservations = new ListView();
            colRTime = new ColumnHeader();
            colRName = new ColumnHeader();
            colRPhone = new ColumnHeader();
            rdoTile = new RadioButton();
            rdoDetails = new RadioButton();
            btnArrive = new Button();
            btnCancel = new Button();
            grpNew.SuspendLayout();
            SuspendLayout();
            //
            // calDays
            //
            calDays.MaxSelectionCount = 1;
            calDays.Location = new Point(8, 8);
            calDays.Size = new Size(250, 180);
            calDays.Name = "calDays";
            calDays.TabIndex = 0;
            calDays.DateChanged += calDays_DateChanged;
            //
            // grpNew
            //
            grpNew.Controls.Add(lblDay);
            grpNew.Controls.Add(lblPatient);
            grpNew.Controls.Add(cboPatient);
            grpNew.Controls.Add(lblDoctor);
            grpNew.Controls.Add(cboDoctor);
            grpNew.Controls.Add(lblTime);
            grpNew.Controls.Add(dtpTime);
            grpNew.Controls.Add(lblLength);
            grpNew.Controls.Add(dudLength);
            grpNew.Controls.Add(btnReserve);
            grpNew.Controls.Add(lblHint);
            grpNew.Location = new Point(8, 200);
            grpNew.Size = new Size(290, 300);
            grpNew.Name = "grpNew";
            grpNew.TabIndex = 1;
            grpNew.Text = "새 예약";
            //
            // lblDay
            //
            lblDay.TextAlign = ContentAlignment.MiddleLeft;
            lblDay.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            lblDay.Location = new Point(12, 26);
            lblDay.Size = new Size(260, 24);
            lblDay.Name = "lblDay";
            lblDay.TabIndex = 0;
            lblDay.Text = "";
            //
            // lblPatient
            //
            lblPatient.TextAlign = ContentAlignment.MiddleLeft;
            lblPatient.Location = new Point(12, 60);
            lblPatient.Size = new Size(64, 24);
            lblPatient.Name = "lblPatient";
            lblPatient.TabIndex = 1;
            lblPatient.Text = "환자";
            //
            // cboPatient
            //
            cboPatient.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboPatient.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboPatient.Location = new Point(80, 58);
            cboPatient.Size = new Size(196, 25);
            cboPatient.Name = "cboPatient";
            cboPatient.TabIndex = 2;
            //
            // lblDoctor
            //
            lblDoctor.TextAlign = ContentAlignment.MiddleLeft;
            lblDoctor.Location = new Point(12, 96);
            lblDoctor.Size = new Size(64, 24);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.TabIndex = 3;
            lblDoctor.Text = "의사";
            //
            // cboDoctor
            //
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Location = new Point(80, 94);
            cboDoctor.Size = new Size(196, 25);
            cboDoctor.Name = "cboDoctor";
            cboDoctor.TabIndex = 4;
            //
            // lblTime
            //
            lblTime.TextAlign = ContentAlignment.MiddleLeft;
            lblTime.Location = new Point(12, 132);
            lblTime.Size = new Size(64, 24);
            lblTime.Name = "lblTime";
            lblTime.TabIndex = 5;
            lblTime.Text = "시작";
            //
            // dtpTime
            //
            dtpTime.CustomFormat = "HH:mm";
            dtpTime.Format = DateTimePickerFormat.Custom;
            dtpTime.ShowUpDown = true;
            dtpTime.Location = new Point(80, 130);
            dtpTime.Size = new Size(110, 25);
            dtpTime.Name = "dtpTime";
            dtpTime.TabIndex = 6;
            //
            // lblLength
            //
            lblLength.TextAlign = ContentAlignment.MiddleLeft;
            lblLength.Location = new Point(12, 168);
            lblLength.Size = new Size(64, 24);
            lblLength.Name = "lblLength";
            lblLength.TabIndex = 7;
            lblLength.Text = "시간";
            //
            // dudLength
            //
            dudLength.Items.Add("60분");
            dudLength.Items.Add("30분");
            dudLength.Items.Add("20분");
            dudLength.Items.Add("10분");
            dudLength.ReadOnly = true;
            dudLength.Location = new Point(80, 166);
            dudLength.Size = new Size(110, 25);
            dudLength.Name = "dudLength";
            dudLength.TabIndex = 8;
            //
            // btnReserve
            //
            btnReserve.Location = new Point(12, 210);
            btnReserve.Size = new Size(264, 42);
            btnReserve.Name = "btnReserve";
            btnReserve.TabIndex = 9;
            btnReserve.Text = "예약하기";
            btnReserve.Click += btnReserve_Click;
            //
            // lblHint
            //
            lblHint.ForeColor = Color.DimGray;
            lblHint.Location = new Point(12, 260);
            lblHint.Size = new Size(264, 30);
            lblHint.Name = "lblHint";
            lblHint.TabIndex = 10;
            lblHint.Text = "굵은 날짜 = 예약이 있는 날";
            //
            // lblList
            //
            lblList.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblList.TextAlign = ContentAlignment.MiddleLeft;
            lblList.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            lblList.Location = new Point(310, 8);
            lblList.Size = new Size(670, 24);
            lblList.Name = "lblList";
            lblList.TabIndex = 2;
            lblList.Text = "";
            //
            // lvReservations
            //
            lvReservations.Columns.AddRange(new ColumnHeader[] { colRTime, colRName, colRPhone });
            lvReservations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvReservations.FullRowSelect = true;
            lvReservations.HideSelection = false;
            lvReservations.MultiSelect = false;
            lvReservations.UseCompatibleStateImageBehavior = false;
            lvReservations.View = View.Tile;
            lvReservations.TileSize = new Size(210, 62);
            lvReservations.Location = new Point(310, 38);
            lvReservations.Size = new Size(672, 608);
            lvReservations.Name = "lvReservations";
            lvReservations.TabIndex = 3;
            lvReservations.SelectedIndexChanged += lvReservations_SelectedIndexChanged;
            //
            // colRTime
            //
            colRTime.Width = 120;
            colRTime.Text = "시간";
            //
            // colRName
            //
            colRName.Width = 120;
            colRName.Text = "환자";
            //
            // colRPhone
            //
            colRPhone.Width = 140;
            colRPhone.Text = "전화번호";
            //
            // rdoTile
            //
            rdoTile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            rdoTile.Appearance = Appearance.Button;
            rdoTile.Checked = true;
            rdoTile.TextAlign = ContentAlignment.MiddleCenter;
            rdoTile.Location = new Point(310, 656);
            rdoTile.Size = new Size(80, 32);
            rdoTile.Name = "rdoTile";
            rdoTile.TabIndex = 4;
            rdoTile.Text = "크게";
            rdoTile.CheckedChanged += rdoView_CheckedChanged;
            //
            // rdoDetails
            //
            rdoDetails.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            rdoDetails.Appearance = Appearance.Button;
            rdoDetails.TextAlign = ContentAlignment.MiddleCenter;
            rdoDetails.Location = new Point(392, 656);
            rdoDetails.Size = new Size(80, 32);
            rdoDetails.Name = "rdoDetails";
            rdoDetails.TabIndex = 5;
            rdoDetails.Text = "표";
            //
            // btnArrive
            //
            btnArrive.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnArrive.Enabled = false;
            btnArrive.Location = new Point(700, 656);
            btnArrive.Size = new Size(136, 34);
            btnArrive.Name = "btnArrive";
            btnArrive.TabIndex = 6;
            btnArrive.Text = "오셨어요 → 접수";
            btnArrive.Click += btnArrive_Click;
            //
            // btnCancel
            //
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Enabled = false;
            btnCancel.Location = new Point(842, 656);
            btnCancel.Size = new Size(140, 34);
            btnCancel.Name = "btnCancel";
            btnCancel.TabIndex = 7;
            btnCancel.Text = "예약 취소";
            btnCancel.Click += btnCancel_Click;
            //
            // ReservationView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(990, 700);
            Controls.Add(calDays);
            Controls.Add(grpNew);
            Controls.Add(lblList);
            Controls.Add(lvReservations);
            Controls.Add(rdoTile);
            Controls.Add(rdoDetails);
            Controls.Add(btnArrive);
            Controls.Add(btnCancel);
            Font = new Font("맑은 고딕", 10F);
            AutoScroll = true;
            AutoScrollMinSize = new Size(800, 560);
            Name = "ReservationView";
            grpNew.ResumeLayout(false);
            grpNew.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MonthCalendar calDays;
        private GroupBox grpNew;
        private Label lblDay;
        private Label lblPatient;
        private ComboBox cboPatient;
        private Label lblDoctor;
        private ComboBox cboDoctor;
        private Label lblTime;
        private DateTimePicker dtpTime;
        private Label lblLength;
        private DomainUpDown dudLength;
        private Button btnReserve;
        private Label lblHint;
        private Label lblList;
        private ListView lvReservations;
        private ColumnHeader colRTime;
        private ColumnHeader colRName;
        private ColumnHeader colRPhone;
        private RadioButton rdoTile;
        private RadioButton rdoDetails;
        private Button btnArrive;
        private Button btnCancel;
    }
}
