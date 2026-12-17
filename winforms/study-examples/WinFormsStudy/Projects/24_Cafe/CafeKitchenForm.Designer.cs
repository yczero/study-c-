namespace WinFormsStudy.Projects
{
    partial class CafeKitchenForm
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
            flpOrders = new FlowLayoutPanel();
            lblEmpty = new Label();
            pnlDone = new Panel();
            lstDone = new ListBox();
            lblDoneTitle = new Label();
            btnPicked = new Button();
            statusStrip1 = new StatusStrip();
            lblConn = new ToolStripStatusLabel();
            lblCounts = new ToolStripStatusLabel();
            lblMessage = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            pnlDone.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // flpOrders
            //
            flpOrders.AutoScroll = true;
            flpOrders.BackColor = Color.FromArgb(236, 232, 226);
            flpOrders.Dock = DockStyle.Fill;
            flpOrders.Location = new Point(0, 0);
            flpOrders.Name = "flpOrders";
            flpOrders.Padding = new Padding(6);
            flpOrders.Size = new Size(640, 598);
            flpOrders.TabIndex = 0;
            //
            // lblEmpty
            //
            lblEmpty.AutoSize = true;
            lblEmpty.BackColor = Color.FromArgb(236, 232, 226);
            lblEmpty.Font = new Font("맑은 고딕", 12F);
            lblEmpty.ForeColor = Color.Gray;
            lblEmpty.Location = new Point(24, 24);
            lblEmpty.Name = "lblEmpty";
            lblEmpty.Size = new Size(204, 21);
            lblEmpty.TabIndex = 1;
            lblEmpty.Text = "들어온 주문이 없어요.";
            lblEmpty.Visible = false;
            //
            // pnlDone
            //
            pnlDone.Controls.Add(lstDone);
            pnlDone.Controls.Add(lblDoneTitle);
            pnlDone.Controls.Add(btnPicked);
            pnlDone.Dock = DockStyle.Right;
            pnlDone.Location = new Point(640, 0);
            pnlDone.Name = "pnlDone";
            pnlDone.Padding = new Padding(8);
            pnlDone.Size = new Size(240, 598);
            pnlDone.TabIndex = 2;
            //
            // lstDone
            //
            lstDone.Dock = DockStyle.Fill;
            lstDone.Font = new Font("맑은 고딕", 13F, FontStyle.Bold);
            lstDone.FormattingEnabled = true;
            lstDone.IntegralHeight = false;
            lstDone.ItemHeight = 23;
            lstDone.Location = new Point(8, 40);
            lstDone.Name = "lstDone";
            lstDone.Size = new Size(224, 496);
            lstDone.TabIndex = 1;
            lstDone.Format += lstDone_Format;
            lstDone.SelectedIndexChanged += lstDone_SelectedIndexChanged;
            //
            // lblDoneTitle
            //
            lblDoneTitle.Dock = DockStyle.Top;
            lblDoneTitle.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            lblDoneTitle.Location = new Point(8, 8);
            lblDoneTitle.Name = "lblDoneTitle";
            lblDoneTitle.Size = new Size(224, 32);
            lblDoneTitle.TabIndex = 0;
            lblDoneTitle.Text = "픽업 대기";
            //
            // btnPicked
            //
            btnPicked.Dock = DockStyle.Bottom;
            btnPicked.Enabled = false;
            btnPicked.Location = new Point(8, 536);
            btnPicked.Name = "btnPicked";
            btnPicked.Size = new Size(224, 54);
            btnPicked.TabIndex = 2;
            btnPicked.Text = "픽업 완료 (손님이 가져감)";
            btnPicked.UseVisualStyleBackColor = true;
            btnPicked.Click += btnPicked_Click;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblConn, lblCounts, lblMessage });
            statusStrip1.Location = new Point(0, 598);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(880, 24);
            statusStrip1.TabIndex = 3;
            //
            // lblConn
            //
            lblConn.ForeColor = Color.Gray;
            lblConn.Name = "lblConn";
            lblConn.Size = new Size(110, 19);
            lblConn.Text = "● 연결하는 중…";
            //
            // lblCounts
            //
            lblCounts.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblCounts.Name = "lblCounts";
            lblCounts.Size = new Size(200, 19);
            lblCounts.Text = "접수 0 · 조리 중 0 · 픽업 대기 0";
            //
            // lblMessage
            //
            lblMessage.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(555, 19);
            lblMessage.Spring = true;
            lblMessage.TextAlign = ContentAlignment.MiddleLeft;
            //
            // timer1
            //
            timer1.Enabled = true;
            timer1.Interval = 30000;
            timer1.Tick += timer1_Tick;
            //
            // CafeKitchenForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(880, 622);
            Controls.Add(lblEmpty);
            Controls.Add(flpOrders);
            Controls.Add(pnlDone);
            Controls.Add(statusStrip1);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(640, 400);
            Name = "CafeKitchenForm";
            Text = "24 카페 주방";
            FormClosed += CafeKitchenForm_FormClosed;
            Load += CafeKitchenForm_Load;
            pnlDone.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flpOrders;
        private Label lblEmpty;
        private Panel pnlDone;
        private ListBox lstDone;
        private Label lblDoneTitle;
        private Button btnPicked;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblConn;
        private ToolStripStatusLabel lblCounts;
        private ToolStripStatusLabel lblMessage;
        private System.Windows.Forms.Timer timer1;
    }
}
