namespace WinFormsStudy.Projects
{
    partial class ReceptionView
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
            grpPatient = new GroupBox();
            tblPatient = new TableLayoutPanel();
            lblNo = new Label();
            lblName = new Label();
            lblBirth = new Label();
            lblGender = new Label();
            lblPhone = new Label();
            lblMemo = new Label();
            lblNoValue = new Label();
            txtName = new TextBox();
            mtbBirth = new MaskedTextBox();
            flpGender = new FlowLayoutPanel();
            rdoFemale = new RadioButton();
            rdoMale = new RadioButton();
            mtbPhone = new MaskedTextBox();
            txtMemo = new TextBox();
            flpButtons = new FlowLayoutPanel();
            btnSave = new Button();
            btnClear = new Button();
            grpRegister = new GroupBox();
            lblTarget = new Label();
            lblSymptom = new Label();
            clbSymptoms = new CheckedListBox();
            lblDoctor = new Label();
            cboDoctor = new ComboBox();
            chkFirst = new CheckBox();
            btnRegister = new Button();
            lblPatients = new Label();
            lvPatients = new ListView();
            colPId = new ColumnHeader();
            colPName = new ColumnHeader();
            colPBirth = new ColumnHeader();
            colPAge = new ColumnHeader();
            colPGender = new ColumnHeader();
            colPPhone = new ColumnHeader();
            colPLast = new ColumnHeader();
            lblToday = new Label();
            lvToday = new ListView();
            colTNo = new ColumnHeader();
            colTName = new ColumnHeader();
            colTDoctor = new ColumnHeader();
            colTTime = new ColumnHeader();
            colTSymptom = new ColumnHeader();
            cmsToday = new ContextMenuStrip(components);
            mniCancelVisit = new ToolStripMenuItem();
            mniShowPatient = new ToolStripMenuItem();
            toolTip1 = new ToolTip(components);
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            grpPatient.SuspendLayout();
            tblPatient.SuspendLayout();
            flpGender.SuspendLayout();
            flpButtons.SuspendLayout();
            grpRegister.SuspendLayout();
            cmsToday.SuspendLayout();
            SuspendLayout();
            //
            // grpPatient
            //
            grpPatient.Controls.Add(tblPatient);
            grpPatient.Location = new Point(8, 6);
            grpPatient.Size = new Size(380, 336);
            grpPatient.Name = "grpPatient";
            grpPatient.TabIndex = 0;
            grpPatient.Text = "환자 정보";
            //
            // tblPatient
            //
            tblPatient.Controls.Add(lblNo, 0, 0);
            tblPatient.Controls.Add(lblName, 0, 1);
            tblPatient.Controls.Add(lblBirth, 0, 2);
            tblPatient.Controls.Add(lblGender, 0, 3);
            tblPatient.Controls.Add(lblPhone, 0, 4);
            tblPatient.Controls.Add(lblMemo, 0, 5);
            tblPatient.Controls.Add(lblNoValue, 1, 0);
            tblPatient.Controls.Add(txtName, 1, 1);
            tblPatient.Controls.Add(mtbBirth, 1, 2);
            tblPatient.Controls.Add(flpGender, 1, 3);
            tblPatient.Controls.Add(mtbPhone, 1, 4);
            tblPatient.Controls.Add(txtMemo, 1, 5);
            tblPatient.Controls.Add(flpButtons, 1, 6);
            tblPatient.Dock = DockStyle.Fill;
            tblPatient.ColumnCount = 2;
            tblPatient.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86F));
            tblPatient.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblPatient.Padding = new Padding(4);
            tblPatient.RowCount = 7;
            tblPatient.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblPatient.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblPatient.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblPatient.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblPatient.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblPatient.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblPatient.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tblPatient.Location = new Point(3, 21);
            tblPatient.Size = new Size(374, 312);
            tblPatient.Name = "tblPatient";
            tblPatient.TabIndex = 0;
            //
            // lblNo
            //
            lblNo.Dock = DockStyle.Fill;
            lblNo.TextAlign = ContentAlignment.MiddleLeft;
            lblNo.Name = "lblNo";
            lblNo.TabIndex = 0;
            lblNo.Text = "차트 번호";
            //
            // lblName
            //
            lblName.Dock = DockStyle.Fill;
            lblName.TextAlign = ContentAlignment.MiddleLeft;
            lblName.Name = "lblName";
            lblName.TabIndex = 1;
            lblName.Text = "이름(&A)";
            //
            // lblBirth
            //
            lblBirth.Dock = DockStyle.Fill;
            lblBirth.TextAlign = ContentAlignment.MiddleLeft;
            lblBirth.Name = "lblBirth";
            lblBirth.TabIndex = 2;
            lblBirth.Text = "생년월일";
            //
            // lblGender
            //
            lblGender.Dock = DockStyle.Fill;
            lblGender.TextAlign = ContentAlignment.MiddleLeft;
            lblGender.Name = "lblGender";
            lblGender.TabIndex = 3;
            lblGender.Text = "성별";
            //
            // lblPhone
            //
            lblPhone.Dock = DockStyle.Fill;
            lblPhone.TextAlign = ContentAlignment.MiddleLeft;
            lblPhone.Name = "lblPhone";
            lblPhone.TabIndex = 4;
            lblPhone.Text = "전화번호";
            //
            // lblMemo
            //
            lblMemo.Dock = DockStyle.Fill;
            lblMemo.TextAlign = ContentAlignment.MiddleLeft;
            lblMemo.Name = "lblMemo";
            lblMemo.TabIndex = 5;
            lblMemo.Text = "메모";
            //
            // lblNoValue
            //
            lblNoValue.Dock = DockStyle.Fill;
            lblNoValue.TextAlign = ContentAlignment.MiddleLeft;
            lblNoValue.ForeColor = Color.DimGray;
            lblNoValue.Name = "lblNoValue";
            lblNoValue.TabIndex = 6;
            lblNoValue.Text = "새 환자";
            //
            // txtName
            //
            txtName.Dock = DockStyle.Fill;
            txtName.Margin = new Padding(3, 4, 26, 3);
            txtName.MaxLength = 20;
            txtName.PlaceholderText = "예: 홍길동";
            txtName.Name = "txtName";
            txtName.TabIndex = 7;
            //
            // mtbBirth
            //
            mtbBirth.Margin = new Padding(3, 4, 3, 3);
            mtbBirth.Mask = "0000-00-00";
            mtbBirth.Size = new Size(110, 25);
            mtbBirth.Name = "mtbBirth";
            mtbBirth.TabIndex = 8;
            toolTip1.SetToolTip(mtbBirth, "숫자 여덟 개만 치면 - 는 저절로 들어가요");
            //
            // flpGender
            //
            flpGender.Controls.Add(rdoFemale);
            flpGender.Controls.Add(rdoMale);
            flpGender.Dock = DockStyle.Fill;
            flpGender.Margin = new Padding(0);
            flpGender.Name = "flpGender";
            flpGender.TabIndex = 9;
            //
            // rdoFemale
            //
            rdoFemale.AutoSize = true;
            rdoFemale.Checked = true;
            rdoFemale.Name = "rdoFemale";
            rdoFemale.TabIndex = 0;
            rdoFemale.Text = "여";
            //
            // rdoMale
            //
            rdoMale.AutoSize = true;
            rdoMale.Name = "rdoMale";
            rdoMale.TabIndex = 1;
            rdoMale.Text = "남";
            //
            // mtbPhone
            //
            mtbPhone.Margin = new Padding(3, 4, 3, 3);
            mtbPhone.Mask = "000-0000-0000";
            mtbPhone.Size = new Size(130, 25);
            mtbPhone.Name = "mtbPhone";
            mtbPhone.TabIndex = 10;
            //
            // txtMemo
            //
            txtMemo.Dock = DockStyle.Fill;
            txtMemo.Margin = new Padding(3, 4, 26, 3);
            txtMemo.Multiline = true;
            txtMemo.ScrollBars = ScrollBars.Vertical;
            txtMemo.Name = "txtMemo";
            txtMemo.TabIndex = 11;
            toolTip1.SetToolTip(txtMemo, "알레르기, 드시는 약처럼 진료 때 꼭 봐야 하는 것");
            //
            // flpButtons
            //
            flpButtons.Controls.Add(btnSave);
            flpButtons.Controls.Add(btnClear);
            flpButtons.Dock = DockStyle.Fill;
            flpButtons.Margin = new Padding(0);
            flpButtons.Name = "flpButtons";
            flpButtons.TabIndex = 12;
            //
            // btnSave
            //
            btnSave.Margin = new Padding(3, 5, 3, 3);
            btnSave.Location = new Point(3, 5);
            btnSave.Size = new Size(110, 34);
            btnSave.Name = "btnSave";
            btnSave.TabIndex = 0;
            btnSave.Text = "저장(&S)";
            btnSave.Click += btnSave_Click;
            //
            // btnClear
            //
            btnClear.Margin = new Padding(3, 5, 3, 3);
            btnClear.Location = new Point(119, 5);
            btnClear.Size = new Size(110, 34);
            btnClear.Name = "btnClear";
            btnClear.TabIndex = 1;
            btnClear.Text = "새로 쓰기";
            btnClear.Click += btnClear_Click;
            //
            // grpRegister
            //
            grpRegister.Controls.Add(lblTarget);
            grpRegister.Controls.Add(lblSymptom);
            grpRegister.Controls.Add(clbSymptoms);
            grpRegister.Controls.Add(lblDoctor);
            grpRegister.Controls.Add(cboDoctor);
            grpRegister.Controls.Add(chkFirst);
            grpRegister.Controls.Add(btnRegister);
            grpRegister.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            grpRegister.Location = new Point(8, 348);
            grpRegister.Size = new Size(380, 344);
            grpRegister.Name = "grpRegister";
            grpRegister.TabIndex = 1;
            grpRegister.Text = "접수하기";
            //
            // lblTarget
            //
            lblTarget.Font = new Font("맑은 고딕", 10.5F, FontStyle.Bold);
            lblTarget.Location = new Point(12, 24);
            lblTarget.Size = new Size(356, 24);
            lblTarget.Name = "lblTarget";
            lblTarget.TabIndex = 0;
            lblTarget.Text = "오른쪽에서 환자를 고르세요";
            //
            // lblSymptom
            //
            lblSymptom.TextAlign = ContentAlignment.MiddleLeft;
            lblSymptom.Location = new Point(12, 50);
            lblSymptom.Size = new Size(200, 24);
            lblSymptom.Name = "lblSymptom";
            lblSymptom.TabIndex = 1;
            lblSymptom.Text = "증상";
            //
            // clbSymptoms
            //
            clbSymptoms.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            clbSymptoms.CheckOnClick = true;
            clbSymptoms.ColumnWidth = 116;
            clbSymptoms.IntegralHeight = false;
            clbSymptoms.MultiColumn = true;
            clbSymptoms.Location = new Point(12, 76);
            clbSymptoms.Size = new Size(356, 132);
            clbSymptoms.Name = "clbSymptoms";
            clbSymptoms.TabIndex = 2;
            //
            // lblDoctor
            //
            lblDoctor.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDoctor.TextAlign = ContentAlignment.MiddleLeft;
            lblDoctor.Location = new Point(12, 218);
            lblDoctor.Size = new Size(70, 24);
            lblDoctor.Name = "lblDoctor";
            lblDoctor.TabIndex = 3;
            lblDoctor.Text = "담당 의사";
            //
            // cboDoctor
            //
            cboDoctor.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cboDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoctor.Location = new Point(86, 216);
            cboDoctor.Size = new Size(282, 25);
            cboDoctor.Name = "cboDoctor";
            cboDoctor.TabIndex = 4;
            //
            // chkFirst
            //
            chkFirst.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkFirst.Location = new Point(86, 250);
            chkFirst.Size = new Size(282, 24);
            chkFirst.Name = "chkFirst";
            chkFirst.TabIndex = 5;
            chkFirst.Text = "처음 오신 분 (초진)";
            //
            // btnRegister
            //
            btnRegister.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRegister.BackColor = Color.FromArgb(0, 121, 107);
            btnRegister.Enabled = false;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Location = new Point(12, 284);
            btnRegister.Size = new Size(356, 46);
            btnRegister.Name = "btnRegister";
            btnRegister.TabIndex = 6;
            btnRegister.Text = "접수하기";
            btnRegister.Click += btnRegister_Click;
            //
            // lblPatients
            //
            lblPatients.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPatients.TextAlign = ContentAlignment.MiddleLeft;
            lblPatients.Font = new Font("맑은 고딕", 10.5F, FontStyle.Bold);
            lblPatients.Location = new Point(400, 6);
            lblPatients.Size = new Size(582, 24);
            lblPatients.Name = "lblPatients";
            lblPatients.TabIndex = 2;
            lblPatients.Text = "환자 목록";
            //
            // lvPatients
            //
            lvPatients.Columns.AddRange(new ColumnHeader[] { colPId, colPName, colPBirth, colPAge, colPGender, colPPhone, colPLast });
            lvPatients.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lvPatients.FullRowSelect = true;
            lvPatients.HideSelection = false;
            lvPatients.MultiSelect = false;
            lvPatients.UseCompatibleStateImageBehavior = false;
            lvPatients.View = View.Details;
            lvPatients.Location = new Point(400, 32);
            lvPatients.Size = new Size(582, 310);
            lvPatients.Name = "lvPatients";
            lvPatients.TabIndex = 3;
            lvPatients.ColumnClick += lvPatients_ColumnClick;
            lvPatients.SelectedIndexChanged += lvPatients_SelectedIndexChanged;
            //
            // colPId
            //
            colPId.Width = 48;
            colPId.Text = "번호";
            //
            // colPName
            //
            colPName.Width = 80;
            colPName.Text = "이름";
            //
            // colPBirth
            //
            colPBirth.Width = 98;
            colPBirth.Text = "생년월일";
            //
            // colPAge
            //
            colPAge.Width = 46;
            colPAge.TextAlign = HorizontalAlignment.Right;
            colPAge.Text = "나이";
            //
            // colPGender
            //
            colPGender.Width = 46;
            colPGender.Text = "성별";
            //
            // colPPhone
            //
            colPPhone.Width = 118;
            colPPhone.Text = "전화번호";
            //
            // colPLast
            //
            colPLast.Width = 88;
            colPLast.Text = "마지막 진료";
            //
            // lblToday
            //
            lblToday.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblToday.TextAlign = ContentAlignment.MiddleLeft;
            lblToday.Font = new Font("맑은 고딕", 10.5F, FontStyle.Bold);
            lblToday.Location = new Point(400, 348);
            lblToday.Size = new Size(582, 24);
            lblToday.Name = "lblToday";
            lblToday.TabIndex = 4;
            lblToday.Text = "오늘 접수  (오른쪽 클릭: 접수 취소)";
            //
            // lvToday
            //
            lvToday.Columns.AddRange(new ColumnHeader[] { colTNo, colTName, colTDoctor, colTTime, colTSymptom });
            lvToday.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvToday.ContextMenuStrip = cmsToday;
            lvToday.FullRowSelect = true;
            lvToday.HideSelection = false;
            lvToday.MultiSelect = false;
            lvToday.UseCompatibleStateImageBehavior = false;
            lvToday.View = View.Details;
            lvToday.Location = new Point(400, 374);
            lvToday.Size = new Size(582, 318);
            lvToday.Name = "lvToday";
            lvToday.TabIndex = 5;
            //
            // colTNo
            //
            colTNo.Width = 80;
            colTNo.Text = "대기 번호";
            //
            // colTName
            //
            colTName.Width = 90;
            colTName.Text = "이름";
            //
            // colTDoctor
            //
            colTDoctor.Width = 90;
            colTDoctor.Text = "의사";
            //
            // colTTime
            //
            colTTime.Width = 90;
            colTTime.Text = "접수 시각";
            //
            // colTSymptom
            //
            colTSymptom.Width = 204;
            colTSymptom.Text = "증상";
            //
            // cmsToday
            //
            cmsToday.Items.AddRange(new ToolStripItem[] { mniCancelVisit, mniShowPatient });
            cmsToday.Name = "cmsToday";
            cmsToday.Opening += cmsToday_Opening;
            //
            // mniCancelVisit
            //
            mniCancelVisit.Name = "mniCancelVisit";
            mniCancelVisit.Text = "접수 취소";
            mniCancelVisit.Click += mniCancelVisit_Click;
            //
            // mniShowPatient
            //
            mniShowPatient.Name = "mniShowPatient";
            mniShowPatient.Text = "환자 정보 보기";
            mniShowPatient.Click += mniShowPatient_Click;
            //
            // toolTip1
            //
            //
            // errorProvider1
            //
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider1.ContainerControl = this;
            //
            // ReceptionView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Size = new Size(990, 700);
            Controls.Add(grpPatient);
            Controls.Add(grpRegister);
            Controls.Add(lblPatients);
            Controls.Add(lvPatients);
            Controls.Add(lblToday);
            Controls.Add(lvToday);
            Font = new Font("맑은 고딕", 10F);
            AutoScroll = true;
            AutoScrollMinSize = new Size(880, 600);
            Name = "ReceptionView";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            grpPatient.ResumeLayout(false);
            grpPatient.PerformLayout();
            tblPatient.ResumeLayout(false);
            tblPatient.PerformLayout();
            flpGender.ResumeLayout(false);
            flpGender.PerformLayout();
            flpButtons.ResumeLayout(false);
            flpButtons.PerformLayout();
            grpRegister.ResumeLayout(false);
            grpRegister.PerformLayout();
            cmsToday.ResumeLayout(false);
            cmsToday.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpPatient;
        private TableLayoutPanel tblPatient;
        private Label lblNo;
        private Label lblName;
        private Label lblBirth;
        private Label lblGender;
        private Label lblPhone;
        private Label lblMemo;
        private Label lblNoValue;
        private TextBox txtName;
        private MaskedTextBox mtbBirth;
        private FlowLayoutPanel flpGender;
        private RadioButton rdoFemale;
        private RadioButton rdoMale;
        private MaskedTextBox mtbPhone;
        private TextBox txtMemo;
        private FlowLayoutPanel flpButtons;
        private Button btnSave;
        private Button btnClear;
        private GroupBox grpRegister;
        private Label lblTarget;
        private Label lblSymptom;
        private CheckedListBox clbSymptoms;
        private Label lblDoctor;
        private ComboBox cboDoctor;
        private CheckBox chkFirst;
        private Button btnRegister;
        private Label lblPatients;
        private ListView lvPatients;
        private ColumnHeader colPId;
        private ColumnHeader colPName;
        private ColumnHeader colPBirth;
        private ColumnHeader colPAge;
        private ColumnHeader colPGender;
        private ColumnHeader colPPhone;
        private ColumnHeader colPLast;
        private Label lblToday;
        private ListView lvToday;
        private ColumnHeader colTNo;
        private ColumnHeader colTName;
        private ColumnHeader colTDoctor;
        private ColumnHeader colTTime;
        private ColumnHeader colTSymptom;
        private ContextMenuStrip cmsToday;
        private ToolStripMenuItem mniCancelVisit;
        private ToolStripMenuItem mniShowPatient;
        private ToolTip toolTip1;
        private ErrorProvider errorProvider1;
    }
}
