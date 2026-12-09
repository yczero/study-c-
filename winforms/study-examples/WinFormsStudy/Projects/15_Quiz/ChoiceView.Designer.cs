namespace WinFormsStudy.Projects
{
    partial class ChoiceView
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
            flpChoices = new FlowLayoutPanel();
            lblHint = new Label();
            SuspendLayout();
            //
            // flpChoices
            //
            flpChoices.AutoScroll = true;
            flpChoices.Dock = DockStyle.Fill;
            flpChoices.FlowDirection = FlowDirection.TopDown;
            flpChoices.Font = new Font("맑은 고딕", 12F);
            flpChoices.Location = new Point(0, 28);
            flpChoices.Name = "flpChoices";
            flpChoices.Padding = new Padding(4);
            flpChoices.Size = new Size(560, 212);
            flpChoices.TabIndex = 1;
            flpChoices.WrapContents = false;
            //
            // lblHint
            //
            lblHint.Dock = DockStyle.Top;
            lblHint.ForeColor = Color.Gray;
            lblHint.Location = new Point(0, 0);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(560, 28);
            lblHint.TabIndex = 0;
            lblHint.Text = "하나만 고르세요";
            //
            // ChoiceView
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(flpChoices);
            Controls.Add(lblHint);
            Font = new Font("맑은 고딕", 10F);
            Name = "ChoiceView";
            Size = new Size(560, 240);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flpChoices;
        private Label lblHint;
    }
}
