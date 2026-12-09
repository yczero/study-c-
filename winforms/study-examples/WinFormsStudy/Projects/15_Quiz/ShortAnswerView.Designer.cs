namespace WinFormsStudy.Projects
{
    partial class ShortAnswerView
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            lblHint = new Label();
            txtAnswer = new TextBox();
            SuspendLayout();
            //
            // lblHint
            //
            lblHint.AutoSize = true;
            lblHint.ForeColor = Color.Gray;
            lblHint.Location = new Point(4, 4);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(275, 19);
            lblHint.TabIndex = 0;
            lblHint.Text = "답을 입력하세요 (띄어쓰기 · 대소문자는 무시)";
            //
            // txtAnswer
            //
            txtAnswer.Font = new Font("맑은 고딕", 16F);
            txtAnswer.Location = new Point(8, 40);
            txtAnswer.Name = "txtAnswer";
            txtAnswer.PlaceholderText = "여기에 입력";
            txtAnswer.Size = new Size(400, 36);
            txtAnswer.TabIndex = 1;
            txtAnswer.TextChanged += txtAnswer_TextChanged;
            //
            // ShortAnswerView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(lblHint);
            Controls.Add(txtAnswer);
            Font = new Font("맑은 고딕", 10F);
            Name = "ShortAnswerView";
            Size = new Size(560, 240);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHint;
        private TextBox txtAnswer;
    }
}
