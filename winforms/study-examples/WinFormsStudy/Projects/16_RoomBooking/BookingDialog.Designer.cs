namespace WinFormsStudy.Projects
{
    partial class BookingDialog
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
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblOwner = new Label();
            cboOwner = new ComboBox();
            lblRoom = new Label();
            cboRoom = new ComboBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblTime = new Label();
            cboStart = new ComboBox();
            lblTilde = new Label();
            cboEnd = new ComboBox();
            lblCheck = new Label();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(24, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(65, 19);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "회의 제목";
            //
            // txtTitle
            //
            txtTitle.Location = new Point(110, 23);
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "예) 주간 회의";
            txtTitle.Size = new Size(280, 25);
            txtTitle.TabIndex = 1;
            txtTitle.TextChanged += Input_Changed;
            //
            // lblOwner
            //
            lblOwner.AutoSize = true;
            lblOwner.Location = new Point(24, 66);
            lblOwner.Name = "lblOwner";
            lblOwner.Size = new Size(51, 19);
            lblOwner.TabIndex = 2;
            lblOwner.Text = "예약자";
            //
            // cboOwner
            //
            cboOwner.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboOwner.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboOwner.Location = new Point(110, 63);
            cboOwner.Name = "cboOwner";
            cboOwner.Size = new Size(180, 25);
            cboOwner.TabIndex = 3;
            cboOwner.TextChanged += Input_Changed;
            //
            // lblRoom
            //
            lblRoom.AutoSize = true;
            lblRoom.Location = new Point(24, 106);
            lblRoom.Name = "lblRoom";
            lblRoom.Size = new Size(51, 19);
            lblRoom.TabIndex = 4;
            lblRoom.Text = "회의실";
            //
            // cboRoom
            //
            cboRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRoom.Location = new Point(110, 103);
            cboRoom.Name = "cboRoom";
            cboRoom.Size = new Size(180, 25);
            cboRoom.TabIndex = 5;
            cboRoom.SelectedIndexChanged += Input_Changed;
            //
            // lblDate
            //
            lblDate.AutoSize = true;
            lblDate.Location = new Point(24, 146);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(37, 19);
            lblDate.TabIndex = 6;
            lblDate.Text = "날짜";
            //
            // dtpDate
            //
            dtpDate.Location = new Point(110, 143);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(180, 25);
            dtpDate.TabIndex = 7;
            dtpDate.ValueChanged += Input_Changed;
            //
            // lblTime
            //
            lblTime.AutoSize = true;
            lblTime.Location = new Point(24, 186);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(37, 19);
            lblTime.TabIndex = 8;
            lblTime.Text = "시간";
            //
            // cboStart
            //
            cboStart.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStart.Location = new Point(110, 183);
            cboStart.MaxDropDownItems = 12;
            cboStart.Name = "cboStart";
            cboStart.Size = new Size(100, 25);
            cboStart.TabIndex = 9;
            cboStart.SelectedIndexChanged += Input_Changed;
            //
            // lblTilde
            //
            lblTilde.AutoSize = true;
            lblTilde.Location = new Point(218, 186);
            lblTilde.Name = "lblTilde";
            lblTilde.Size = new Size(18, 19);
            lblTilde.TabIndex = 10;
            lblTilde.Text = "~";
            //
            // cboEnd
            //
            cboEnd.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEnd.Location = new Point(242, 183);
            cboEnd.MaxDropDownItems = 12;
            cboEnd.Name = "cboEnd";
            cboEnd.Size = new Size(100, 25);
            cboEnd.TabIndex = 11;
            cboEnd.SelectedIndexChanged += Input_Changed;
            //
            // lblCheck
            //
            lblCheck.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblCheck.Location = new Point(24, 226);
            lblCheck.Name = "lblCheck";
            lblCheck.Size = new Size(372, 44);
            lblCheck.TabIndex = 12;
            lblCheck.Text = "✔ 예약할 수 있어요";
            //
            // btnOk
            //
            btnOk.Location = new Point(186, 282);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(100, 36);
            btnOk.TabIndex = 13;
            btnOk.Text = "저장";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(296, 282);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 36);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // BookingDialog
            //
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnCancel;
            ClientSize = new Size(420, 336);
            Controls.Add(lblTitle);
            Controls.Add(txtTitle);
            Controls.Add(lblOwner);
            Controls.Add(cboOwner);
            Controls.Add(lblRoom);
            Controls.Add(cboRoom);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(lblTime);
            Controls.Add(cboStart);
            Controls.Add(lblTilde);
            Controls.Add(cboEnd);
            Controls.Add(lblCheck);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BookingDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "새 예약";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblOwner;
        private ComboBox cboOwner;
        private Label lblRoom;
        private ComboBox cboRoom;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblTime;
        private ComboBox cboStart;
        private Label lblTilde;
        private ComboBox cboEnd;
        private Label lblCheck;
        private Button btnOk;
        private Button btnCancel;
    }
}
