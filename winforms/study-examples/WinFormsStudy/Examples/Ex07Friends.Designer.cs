namespace WinFormsStudy.Examples
{
    partial class Ex07Friends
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
            lstFriends = new ListBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnRemove = new Button();
            lblInfo = new Label();
            SuspendLayout();
            //
            // lstFriends
            //
            lstFriends.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstFriends.FormattingEnabled = true;
            lstFriends.ItemHeight = 17;
            lstFriends.Location = new Point(12, 12);
            lstFriends.Name = "lstFriends";
            lstFriends.Size = new Size(330, 242);
            lstFriends.TabIndex = 0;
            lstFriends.SelectedIndexChanged += lstFriends_SelectedIndexChanged;
            lstFriends.DoubleClick += lstFriends_DoubleClick;
            //
            // btnAdd
            //
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Location = new Point(354, 12);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 34);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "추가...";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            //
            // btnEdit
            //
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.Enabled = false;
            btnEdit.Location = new Point(354, 52);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 34);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "수정...";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            //
            // btnRemove
            //
            btnRemove.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRemove.Enabled = false;
            btnRemove.Location = new Point(354, 92);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(110, 34);
            btnRemove.TabIndex = 3;
            btnRemove.Text = "삭제";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            //
            // lblInfo
            //
            lblInfo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblInfo.ForeColor = Color.DimGray;
            lblInfo.Location = new Point(12, 262);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(452, 24);
            lblInfo.TabIndex = 4;
            lblInfo.Text = "추가… = 입력 창(Ex07FriendDialog) 열기 · 더블클릭 = 수정";
            //
            // Ex07Friends
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(476, 296);
            Controls.Add(lblInfo);
            Controls.Add(btnRemove);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(lstFriends);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(420, 260);
            Name = "Ex07Friends";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "07 친구 목록 (여러 폼)";
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstFriends;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnRemove;
        private Label lblInfo;
    }
}
