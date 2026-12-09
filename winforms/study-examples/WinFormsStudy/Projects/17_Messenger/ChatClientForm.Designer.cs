namespace WinFormsStudy.Projects
{
    partial class ChatClientForm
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
            lblName = new Label();
            txtName = new TextBox();
            btnConnect = new Button();
            btnDisconnect = new Button();
            lblState = new Label();
            pnlUsers = new Panel();
            lstUsers = new ListBox();
            lblUsers = new Label();
            pnlInput = new Panel();
            txtMessage = new TextBox();
            btnSend = new Button();
            lstChat = new ListBox();
            pnlTop.SuspendLayout();
            pnlUsers.SuspendLayout();
            pnlInput.SuspendLayout();
            SuspendLayout();
            //
            // pnlTop
            //
            pnlTop.BackColor = Color.FromArgb(240, 244, 250);
            pnlTop.Controls.Add(lblName);
            pnlTop.Controls.Add(txtName);
            pnlTop.Controls.Add(btnConnect);
            pnlTop.Controls.Add(btnDisconnect);
            pnlTop.Controls.Add(lblState);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(560, 56);
            pnlTop.TabIndex = 0;
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Location = new Point(12, 18);
            lblName.Name = "lblName";
            lblName.Size = new Size(37, 19);
            lblName.TabIndex = 0;
            lblName.Text = "이름";
            //
            // txtName
            //
            txtName.Location = new Point(54, 15);
            txtName.MaxLength = 10;
            txtName.Name = "txtName";
            txtName.Size = new Size(110, 25);
            txtName.TabIndex = 1;
            txtName.KeyDown += txtName_KeyDown;
            //
            // btnConnect
            //
            btnConnect.Location = new Point(172, 10);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(80, 36);
            btnConnect.TabIndex = 2;
            btnConnect.Text = "접속";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            //
            // btnDisconnect
            //
            btnDisconnect.Location = new Point(258, 10);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(80, 36);
            btnDisconnect.TabIndex = 3;
            btnDisconnect.Text = "끊기";
            btnDisconnect.UseVisualStyleBackColor = true;
            btnDisconnect.Click += btnDisconnect_Click;
            //
            // lblState
            //
            lblState.AutoSize = true;
            lblState.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblState.ForeColor = Color.Gray;
            lblState.Location = new Point(350, 18);
            lblState.Name = "lblState";
            lblState.Size = new Size(90, 19);
            lblState.TabIndex = 4;
            lblState.Text = "● 연결 안 됨";
            //
            // pnlUsers
            //
            pnlUsers.Controls.Add(lstUsers);
            pnlUsers.Controls.Add(lblUsers);
            pnlUsers.Dock = DockStyle.Right;
            pnlUsers.Location = new Point(430, 56);
            pnlUsers.Name = "pnlUsers";
            pnlUsers.Padding = new Padding(6, 6, 8, 6);
            pnlUsers.Size = new Size(130, 450);
            pnlUsers.TabIndex = 2;
            //
            // lstUsers
            //
            lstUsers.Dock = DockStyle.Fill;
            lstUsers.IntegralHeight = false;
            lstUsers.ItemHeight = 17;
            lstUsers.Location = new Point(6, 32);
            lstUsers.Name = "lstUsers";
            lstUsers.Size = new Size(116, 412);
            lstUsers.TabIndex = 1;
            //
            // lblUsers
            //
            lblUsers.Dock = DockStyle.Top;
            lblUsers.Font = new Font("맑은 고딕", 10F, FontStyle.Bold);
            lblUsers.Location = new Point(6, 6);
            lblUsers.Name = "lblUsers";
            lblUsers.Size = new Size(116, 26);
            lblUsers.TabIndex = 0;
            lblUsers.Text = "접속자";
            //
            // pnlInput
            //
            pnlInput.BackColor = Color.FromArgb(240, 244, 250);
            pnlInput.Controls.Add(txtMessage);
            pnlInput.Controls.Add(btnSend);
            pnlInput.Dock = DockStyle.Bottom;
            pnlInput.Location = new Point(0, 506);
            pnlInput.Name = "pnlInput";
            pnlInput.Size = new Size(560, 54);
            pnlInput.TabIndex = 3;
            //
            // txtMessage
            //
            txtMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMessage.Font = new Font("맑은 고딕", 11F);
            txtMessage.Location = new Point(10, 12);
            txtMessage.MaxLength = 500;
            txtMessage.Name = "txtMessage";
            txtMessage.PlaceholderText = "메시지를 입력하고 Enter";
            txtMessage.Size = new Size(452, 27);
            txtMessage.TabIndex = 0;
            //
            // btnSend
            //
            btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSend.BackColor = Color.FromArgb(52, 120, 200);
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(470, 9);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(80, 34);
            btnSend.TabIndex = 1;
            btnSend.Text = "보내기";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            //
            // lstChat
            //
            lstChat.BackColor = Color.FromArgb(214, 224, 236);
            lstChat.BorderStyle = BorderStyle.None;
            lstChat.Dock = DockStyle.Fill;
            lstChat.DrawMode = DrawMode.OwnerDrawVariable;
            lstChat.IntegralHeight = false;
            lstChat.Location = new Point(0, 56);
            lstChat.Name = "lstChat";
            lstChat.SelectionMode = SelectionMode.None;
            lstChat.Size = new Size(430, 450);
            lstChat.TabIndex = 1;
            lstChat.DrawItem += lstChat_DrawItem;
            lstChat.MeasureItem += lstChat_MeasureItem;
            lstChat.Resize += lstChat_Resize;
            //
            // ChatClientForm
            //
            AcceptButton = btnSend;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(560, 560);
            Controls.Add(lstChat);
            Controls.Add(pnlUsers);
            Controls.Add(pnlInput);
            Controls.Add(pnlTop);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(460, 400);
            Name = "ChatClientForm";
            Text = "대화 창";
            FormClosed += ChatClientForm_FormClosed;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlUsers.ResumeLayout(false);
            pnlInput.ResumeLayout(false);
            pnlInput.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblName;
        private TextBox txtName;
        private Button btnConnect;
        private Button btnDisconnect;
        private Label lblState;
        private Panel pnlUsers;
        private ListBox lstUsers;
        private Label lblUsers;
        private Panel pnlInput;
        private TextBox txtMessage;
        private Button btnSend;
        private ListBox lstChat;
    }
}
