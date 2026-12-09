namespace WinFormsStudy
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSub = new Label();
            flpExamples = new FlowLayoutPanel();
            SuspendLayout();
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("맑은 고딕", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(234, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "WinForms 예제 모음";
            //
            // lblSub
            //
            lblSub.AutoSize = true;
            lblSub.ForeColor = Color.DimGray;
            lblSub.Location = new Point(22, 54);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(380, 19);
            lblSub.TabIndex = 1;
            lblSub.Text = "버튼을 누르면 예제 창이 열립니다. 코드는 Examples, Projects 폴더에 있어요.";
            //
            // flpExamples
            //
            flpExamples.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpExamples.AutoScroll = true;
            flpExamples.FlowDirection = FlowDirection.TopDown;
            flpExamples.Location = new Point(20, 86);
            flpExamples.Name = "flpExamples";
            flpExamples.Size = new Size(460, 868);
            flpExamples.TabIndex = 2;
            flpExamples.WrapContents = false;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(500, 972);
            Controls.Add(flpExamples);
            Controls.Add(lblSub);
            Controls.Add(lblTitle);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(440, 400);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WinForms 예제 모음";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSub;
        private FlowLayoutPanel flpExamples;
    }
}
