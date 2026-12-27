namespace WinFormsStudy.Projects
{
    partial class HistoryDialog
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
            splitContainer1 = new SplitContainer();
            lstVisits = new ListBox();
            rtbDetail = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            //
            // splitContainer1
            //
            splitContainer1.Panel1.Controls.Add(lstVisits);
            splitContainer1.Panel2.Controls.Add(rtbDetail);
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Size = new Size(760, 480);
            splitContainer1.SplitterDistance = 230;
            splitContainer1.Name = "splitContainer1";
            splitContainer1.TabIndex = 0;
            //
            // lstVisits
            //
            lstVisits.Dock = DockStyle.Fill;
            lstVisits.FormattingEnabled = true;
            lstVisits.IntegralHeight = false;
            lstVisits.Name = "lstVisits";
            lstVisits.TabIndex = 0;
            lstVisits.SelectedIndexChanged += lstVisits_SelectedIndexChanged;
            lstVisits.Format += lstVisits_Format;
            //
            // rtbDetail
            //
            rtbDetail.Dock = DockStyle.Fill;
            rtbDetail.BackColor = Color.White;
            rtbDetail.BorderStyle = BorderStyle.None;
            rtbDetail.ReadOnly = true;
            rtbDetail.Name = "rtbDetail";
            rtbDetail.TabIndex = 1;
            //
            // HistoryDialog
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(760, 480);
            Controls.Add(splitContainer1);
            Font = new Font("맑은 고딕", 10F);
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Name = "HistoryDialog";
            Text = "지난 진료";
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private SplitContainer splitContainer1;
        private ListBox lstVisits;
        private RichTextBox rtbDetail;
    }
}
