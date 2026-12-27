namespace WinFormsStudy.Projects
{
    partial class SettingsDialog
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
            gridSettings = new PropertyGrid();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            //
            // gridSettings
            //
            gridSettings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridSettings.PropertySort = PropertySort.Categorized;
            gridSettings.Location = new Point(12, 12);
            gridSettings.Size = new Size(456, 450);
            gridSettings.Name = "gridSettings";
            gridSettings.TabIndex = 0;
            //
            // btnOk
            //
            btnOk.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOk.Location = new Point(272, 474);
            btnOk.Size = new Size(94, 34);
            btnOk.Name = "btnOk";
            btnOk.TabIndex = 1;
            btnOk.Text = "저장";
            btnOk.Click += btnOk_Click;
            //
            // btnCancel
            //
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(374, 474);
            btnCancel.Size = new Size(94, 34);
            btnCancel.Name = "btnCancel";
            btnCancel.TabIndex = 2;
            btnCancel.Text = "취소";
            //
            // SettingsDialog
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(480, 520);
            Controls.Add(gridSettings);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
            Font = new Font("맑은 고딕", 10F);
            AcceptButton = btnOk;
            CancelButton = btnCancel;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(400, 420);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "SettingsDialog";
            Text = "설정";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PropertyGrid gridSettings;
        private Button btnOk;
        private Button btnCancel;
    }
}
