namespace WinFormsStudy.Examples
{
    partial class Ex01Hello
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
            lblName = new Label();
            txtName = new TextBox();
            btnHello = new Button();
            lblResult = new Label();
            btnColor = new Button();
            SuspendLayout();
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(126, 19);
            lblName.TabIndex = 0;
            lblName.Text = "이름을 입력하세요";
            //
            // txtName
            //
            txtName.Location = new Point(20, 46);
            txtName.Name = "txtName";
            txtName.PlaceholderText = "예: 홍길동";
            txtName.Size = new Size(260, 25);
            txtName.TabIndex = 1;
            txtName.TextChanged += txtName_TextChanged;
            //
            // btnHello
            //
            btnHello.Enabled = false;
            btnHello.Location = new Point(290, 44);
            btnHello.Name = "btnHello";
            btnHello.Size = new Size(110, 30);
            btnHello.TabIndex = 2;
            btnHello.Text = "인사하기";
            btnHello.UseVisualStyleBackColor = true;
            btnHello.Click += btnHello_Click;
            //
            // lblResult
            //
            lblResult.BackColor = Color.WhiteSmoke;
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Font = new Font("맑은 고딕", 14F, FontStyle.Bold);
            lblResult.Location = new Point(20, 90);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(380, 70);
            lblResult.TabIndex = 3;
            lblResult.Text = "여기에 인사가 나와요";
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnColor
            //
            btnColor.Location = new Point(20, 176);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(160, 32);
            btnColor.TabIndex = 4;
            btnColor.Text = "배경색 바꾸기";
            btnColor.UseVisualStyleBackColor = true;
            btnColor.Click += btnColor_Click;
            //
            // Ex01Hello
            //
            AcceptButton = btnHello;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(420, 228);
            Controls.Add(btnColor);
            Controls.Add(lblResult);
            Controls.Add(btnHello);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Font = new Font("맑은 고딕", 10F);
            Name = "Ex01Hello";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "01 인사하기";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Button btnHello;
        private Label lblResult;
        private Button btnColor;
    }
}
