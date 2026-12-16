namespace WinFormsStudy.Projects
{
    partial class CardEditDialog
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
            lblTitleCaption = new Label();
            txtTitle = new TextBox();
            lblNoteCaption = new Label();
            txtNote = new TextBox();
            lblPriorityCaption = new Label();
            cboPriority = new ComboBox();
            lblStatusCaption = new Label();
            cboStatus = new ComboBox();
            chkDue = new CheckBox();
            dtpDue = new DateTimePicker();
            lblTagsCaption = new Label();
            txtTags = new TextBox();
            grpChecklist = new GroupBox();
            clbChecklist = new CheckedListBox();
            btnUp = new Button();
            btnDown = new Button();
            btnRemoveItem = new Button();
            txtNewItem = new TextBox();
            btnAddItem = new Button();
            btnOk = new Button();
            btnCancel = new Button();
            errorProvider1 = new ErrorProvider(components);
            grpChecklist.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            //
            // lblTitleCaption
            //
            lblTitleCaption.AutoSize = true;
            lblTitleCaption.Location = new Point(18, 20);
            lblTitleCaption.Name = "lblTitleCaption";
            lblTitleCaption.Size = new Size(37, 19);
            lblTitleCaption.TabIndex = 0;
            lblTitleCaption.Text = "제목";
            //
            // txtTitle
            //
            txtTitle.Location = new Point(100, 16);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(330, 25);
            txtTitle.TabIndex = 1;
            //
            // lblNoteCaption
            //
            lblNoteCaption.AutoSize = true;
            lblNoteCaption.Location = new Point(18, 56);
            lblNoteCaption.Name = "lblNoteCaption";
            lblNoteCaption.Size = new Size(37, 19);
            lblNoteCaption.TabIndex = 2;
            lblNoteCaption.Text = "메모";
            //
            // txtNote
            //
            txtNote.Location = new Point(100, 52);
            txtNote.Multiline = true;
            txtNote.Name = "txtNote";
            txtNote.ScrollBars = ScrollBars.Vertical;
            txtNote.Size = new Size(330, 70);
            txtNote.TabIndex = 3;
            //
            // lblPriorityCaption
            //
            lblPriorityCaption.AutoSize = true;
            lblPriorityCaption.Location = new Point(18, 138);
            lblPriorityCaption.Name = "lblPriorityCaption";
            lblPriorityCaption.Size = new Size(51, 19);
            lblPriorityCaption.TabIndex = 4;
            lblPriorityCaption.Text = "중요도";
            //
            // cboPriority
            //
            cboPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPriority.Items.AddRange(new object[] { "낮음", "보통", "높음" });
            cboPriority.Location = new Point(100, 134);
            cboPriority.Name = "cboPriority";
            cboPriority.Size = new Size(110, 25);
            cboPriority.TabIndex = 5;
            //
            // lblStatusCaption
            //
            lblStatusCaption.AutoSize = true;
            lblStatusCaption.Location = new Point(236, 138);
            lblStatusCaption.Name = "lblStatusCaption";
            lblStatusCaption.Size = new Size(23, 19);
            lblStatusCaption.TabIndex = 6;
            lblStatusCaption.Text = "칸";
            //
            // cboStatus
            //
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.AddRange(new object[] { "할 일", "하는 중", "완료" });
            cboStatus.Location = new Point(270, 134);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(160, 25);
            cboStatus.TabIndex = 7;
            //
            // chkDue
            //
            chkDue.AutoSize = true;
            chkDue.Location = new Point(18, 174);
            chkDue.Name = "chkDue";
            chkDue.Size = new Size(66, 23);
            chkDue.TabIndex = 8;
            chkDue.Text = "마감일";
            chkDue.UseVisualStyleBackColor = true;
            chkDue.CheckedChanged += chkDue_CheckedChanged;
            //
            // dtpDue
            //
            dtpDue.CustomFormat = "yyyy년 M월 d일 dddd";
            dtpDue.Format = DateTimePickerFormat.Custom;
            dtpDue.Location = new Point(100, 172);
            dtpDue.Name = "dtpDue";
            dtpDue.Size = new Size(220, 25);
            dtpDue.TabIndex = 9;
            //
            // lblTagsCaption
            //
            lblTagsCaption.AutoSize = true;
            lblTagsCaption.Location = new Point(18, 214);
            lblTagsCaption.Name = "lblTagsCaption";
            lblTagsCaption.Size = new Size(37, 19);
            lblTagsCaption.TabIndex = 10;
            lblTagsCaption.Text = "태그";
            //
            // txtTags
            //
            txtTags.Location = new Point(100, 210);
            txtTags.Name = "txtTags";
            txtTags.PlaceholderText = "쉼표로 나눠서 (예: 공부, 깃허브)";
            txtTags.Size = new Size(330, 25);
            txtTags.TabIndex = 11;
            //
            // grpChecklist
            //
            grpChecklist.Controls.Add(clbChecklist);
            grpChecklist.Controls.Add(btnUp);
            grpChecklist.Controls.Add(btnDown);
            grpChecklist.Controls.Add(btnRemoveItem);
            grpChecklist.Controls.Add(txtNewItem);
            grpChecklist.Controls.Add(btnAddItem);
            grpChecklist.Location = new Point(18, 250);
            grpChecklist.Name = "grpChecklist";
            grpChecklist.Size = new Size(412, 220);
            grpChecklist.TabIndex = 12;
            grpChecklist.TabStop = false;
            grpChecklist.Text = "체크리스트";
            //
            // clbChecklist
            //
            clbChecklist.CheckOnClick = true;
            clbChecklist.IntegralHeight = false;
            clbChecklist.Location = new Point(12, 28);
            clbChecklist.Name = "clbChecklist";
            clbChecklist.Size = new Size(286, 140);
            clbChecklist.TabIndex = 0;
            clbChecklist.SelectedIndexChanged += clbChecklist_SelectedIndexChanged;
            //
            // btnUp
            //
            btnUp.Location = new Point(306, 28);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(94, 30);
            btnUp.TabIndex = 1;
            btnUp.Text = "▲ 위로";
            btnUp.UseVisualStyleBackColor = true;
            btnUp.Click += btnUp_Click;
            //
            // btnDown
            //
            btnDown.Location = new Point(306, 64);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(94, 30);
            btnDown.TabIndex = 2;
            btnDown.Text = "▼ 아래로";
            btnDown.UseVisualStyleBackColor = true;
            btnDown.Click += btnDown_Click;
            //
            // btnRemoveItem
            //
            btnRemoveItem.Location = new Point(306, 100);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(94, 30);
            btnRemoveItem.TabIndex = 3;
            btnRemoveItem.Text = "삭제";
            btnRemoveItem.UseVisualStyleBackColor = true;
            btnRemoveItem.Click += btnRemoveItem_Click;
            //
            // txtNewItem
            //
            txtNewItem.Location = new Point(12, 178);
            txtNewItem.Name = "txtNewItem";
            txtNewItem.PlaceholderText = "할 일을 적고 Enter";
            txtNewItem.Size = new Size(286, 25);
            txtNewItem.TabIndex = 4;
            txtNewItem.KeyDown += txtNewItem_KeyDown;
            //
            // btnAddItem
            //
            btnAddItem.Location = new Point(306, 175);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(94, 30);
            btnAddItem.TabIndex = 5;
            btnAddItem.Text = "추가";
            btnAddItem.UseVisualStyleBackColor = true;
            btnAddItem.Click += btnAddItem_Click;
            //
            // btnOk
            //
            btnOk.Location = new Point(238, 484);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(94, 32);
            btnOk.TabIndex = 13;
            btnOk.Text = "저장";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            //
            // btnCancel
            //
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(336, 484);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 32);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "취소";
            btnCancel.UseVisualStyleBackColor = true;
            //
            // errorProvider1
            //
            errorProvider1.ContainerControl = this;
            //
            // CardEditDialog
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = btnCancel;
            ClientSize = new Size(448, 530);
            Controls.Add(lblTitleCaption);
            Controls.Add(txtTitle);
            Controls.Add(lblNoteCaption);
            Controls.Add(txtNote);
            Controls.Add(lblPriorityCaption);
            Controls.Add(cboPriority);
            Controls.Add(lblStatusCaption);
            Controls.Add(cboStatus);
            Controls.Add(chkDue);
            Controls.Add(dtpDue);
            Controls.Add(lblTagsCaption);
            Controls.Add(txtTags);
            Controls.Add(grpChecklist);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            Font = new Font("맑은 고딕", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CardEditDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "카드 수정";
            grpChecklist.ResumeLayout(false);
            grpChecklist.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitleCaption;
        private TextBox txtTitle;
        private Label lblNoteCaption;
        private TextBox txtNote;
        private Label lblPriorityCaption;
        private ComboBox cboPriority;
        private Label lblStatusCaption;
        private ComboBox cboStatus;
        private CheckBox chkDue;
        private DateTimePicker dtpDue;
        private Label lblTagsCaption;
        private TextBox txtTags;
        private GroupBox grpChecklist;
        private CheckedListBox clbChecklist;
        private Button btnUp;
        private Button btnDown;
        private Button btnRemoveItem;
        private TextBox txtNewItem;
        private Button btnAddItem;
        private Button btnOk;
        private Button btnCancel;
        private ErrorProvider errorProvider1;
    }
}
