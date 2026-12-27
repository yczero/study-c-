namespace WinFormsStudy.Projects
{
    partial class CinemaForm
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
            colTime = new ColumnHeader();
            colTitle = new ColumnHeader();
            colRating = new ColumnHeader();
            colHall = new ColumnHeader();
            colLeft = new ColumnHeader();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lvShows = new ListView();
            lblShow = new Label();
            seatMap1 = new SeatMap();
            pnlFree = new Panel();
            lblFree = new Label();
            pnlMine = new Panel();
            lblMine = new Label();
            pnlHeld = new Panel();
            lblHeld = new Label();
            pnlSold = new Panel();
            lblSold = new Label();
            pnlPay = new Panel();
            lblSeats = new Label();
            lblTeens = new Label();
            numTeens = new NumericUpDown();
            lblPrice = new Label();
            lblTime = new Label();
            lblTotal = new Label();
            btnBook = new Button();
            statusStrip1 = new StatusStrip();
            lblConn = new ToolStripStatusLabel();
            lblMessage = new ToolStripStatusLabel();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)numTeens).BeginInit();
            pnlPay.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // colTime
            //
            colTime.Text = "시작";
            colTime.Width = 70;
            //
            // colTitle
            //
            colTitle.Text = "영화";
            colTitle.Width = 300;
            //
            // colRating
            //
            colRating.Text = "등급";
            colRating.Width = 80;
            //
            // colHall
            //
            colHall.Text = "상영관";
            colHall.Width = 170;
            //
            // colLeft
            //
            colLeft.Text = "남은 좌석";
            colLeft.Width = 180;
            //
            // lblDate
            //
            lblDate.Location = new Point(12, 15);
            lblDate.Size = new Size(44, 24);
            lblDate.Text = "날짜";
            lblDate.Name = "lblDate";
            lblDate.TabIndex = 0;
            //
            // dtpDate
            //
            dtpDate.Location = new Point(58, 11);
            dtpDate.Size = new Size(220, 25);
            dtpDate.ValueChanged += dtpDate_ValueChanged;
            dtpDate.Name = "dtpDate";
            dtpDate.TabIndex = 1;
            //
            // lvShows
            //
            lvShows.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lvShows.Columns.AddRange(new ColumnHeader[] { colTime, colTitle, colRating, colHall, colLeft });
            lvShows.FullRowSelect = true;
            lvShows.HideSelection = false;
            lvShows.Location = new Point(12, 44);
            lvShows.MultiSelect = false;
            lvShows.Size = new Size(836, 206);
            lvShows.UseCompatibleStateImageBehavior = false;
            lvShows.View = View.Details;
            lvShows.ItemSelectionChanged += lvShows_ItemSelectionChanged;
            lvShows.Name = "lvShows";
            lvShows.TabIndex = 2;
            //
            // lblShow
            //
            lblShow.Location = new Point(12, 258);
            lblShow.Size = new Size(836, 28);
            lblShow.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblShow.Font = new Font("맑은 고딕", 12F, FontStyle.Bold);
            lblShow.Text = "위에서 상영을 고르세요";
            lblShow.Name = "lblShow";
            lblShow.TabIndex = 3;
            //
            // seatMap1
            //
            seatMap1.AccessibleName = "좌석표";
            seatMap1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            seatMap1.BackColor = Color.FromArgb(32, 34, 42);
            seatMap1.Location = new Point(12, 290);
            seatMap1.Size = new Size(836, 360);
            seatMap1.Name = "seatMap1";
            seatMap1.TabIndex = 4;
            //
            // pnlFree
            //
            pnlFree.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pnlFree.Location = new Point(12, 660);
            pnlFree.Size = new Size(16, 16);
            pnlFree.Name = "pnlFree";
            pnlFree.TabIndex = 5;
            //
            // lblFree
            //
            lblFree.Location = new Point(32, 657);
            lblFree.Size = new Size(64, 22);
            lblFree.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblFree.Text = "빈 좌석";
            lblFree.Name = "lblFree";
            lblFree.TabIndex = 6;
            //
            // pnlMine
            //
            pnlMine.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pnlMine.Location = new Point(108, 660);
            pnlMine.Size = new Size(16, 16);
            pnlMine.Name = "pnlMine";
            pnlMine.TabIndex = 7;
            //
            // lblMine
            //
            lblMine.Location = new Point(128, 657);
            lblMine.Size = new Size(104, 22);
            lblMine.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMine.Text = "내가 고른 좌석";
            lblMine.Name = "lblMine";
            lblMine.TabIndex = 8;
            //
            // pnlHeld
            //
            pnlHeld.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pnlHeld.Location = new Point(244, 660);
            pnlHeld.Size = new Size(16, 16);
            pnlHeld.Name = "pnlHeld";
            pnlHeld.TabIndex = 9;
            //
            // lblHeld
            //
            lblHeld.Location = new Point(264, 657);
            lblHeld.Size = new Size(138, 22);
            lblHeld.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblHeld.Text = "다른 분이 고르는 중";
            lblHeld.Name = "lblHeld";
            lblHeld.TabIndex = 10;
            //
            // pnlSold
            //
            pnlSold.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            pnlSold.Location = new Point(414, 660);
            pnlSold.Size = new Size(16, 16);
            pnlSold.Name = "pnlSold";
            pnlSold.TabIndex = 11;
            //
            // lblSold
            //
            lblSold.Location = new Point(434, 657);
            lblSold.Size = new Size(56, 22);
            lblSold.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSold.Text = "예매됨";
            lblSold.Name = "lblSold";
            lblSold.TabIndex = 12;
            //
            // pnlPay
            //
            pnlPay.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlPay.BackColor = Color.White;
            pnlPay.BorderStyle = BorderStyle.FixedSingle;
            pnlPay.Location = new Point(12, 688);
            pnlPay.Size = new Size(836, 86);
            pnlPay.Controls.Add(lblSeats);
            pnlPay.Controls.Add(lblTeens);
            pnlPay.Controls.Add(numTeens);
            pnlPay.Controls.Add(lblPrice);
            pnlPay.Controls.Add(lblTime);
            pnlPay.Controls.Add(lblTotal);
            pnlPay.Controls.Add(btnBook);
            pnlPay.Name = "pnlPay";
            pnlPay.TabIndex = 13;
            //
            // lblSeats
            //
            lblSeats.Location = new Point(12, 12);
            lblSeats.Size = new Size(400, 26);
            lblSeats.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            lblSeats.Text = "고른 좌석이 없어요";
            lblSeats.Name = "lblSeats";
            lblSeats.TabIndex = 0;
            //
            // lblTeens
            //
            lblTeens.Location = new Point(12, 49);
            lblTeens.Size = new Size(52, 24);
            lblTeens.Text = "청소년";
            lblTeens.Name = "lblTeens";
            lblTeens.TabIndex = 1;
            //
            // numTeens
            //
            numTeens.Location = new Point(66, 46);
            numTeens.Maximum = new decimal(new int[] { 0, 0, 0, 0 });
            numTeens.Size = new Size(56, 25);
            numTeens.ValueChanged += numTeens_ValueChanged;
            numTeens.Name = "numTeens";
            numTeens.TabIndex = 2;
            //
            // lblPrice
            //
            lblPrice.Location = new Point(126, 49);
            lblPrice.Size = new Size(290, 24);
            lblPrice.Text = "명   (어른 14,000원 · 청소년 11,000원)";
            lblPrice.Name = "lblPrice";
            lblPrice.TabIndex = 3;
            //
            // lblTime
            //
            lblTime.Location = new Point(430, 12);
            lblTime.Size = new Size(190, 26);
            lblTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTime.TextAlign = ContentAlignment.MiddleRight;
            lblTime.Text = "";
            lblTime.Name = "lblTime";
            lblTime.TabIndex = 4;
            //
            // lblTotal
            //
            lblTotal.Location = new Point(430, 40);
            lblTotal.Size = new Size(190, 34);
            lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotal.Font = new Font("맑은 고딕", 16F, FontStyle.Bold);
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            lblTotal.Text = "0원";
            lblTotal.Name = "lblTotal";
            lblTotal.TabIndex = 5;
            //
            // btnBook
            //
            btnBook.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBook.BackColor = Color.FromArgb(200, 50, 60);
            btnBook.FlatStyle = FlatStyle.Flat;
            btnBook.Font = new Font("맑은 고딕", 13F, FontStyle.Bold);
            btnBook.ForeColor = Color.White;
            btnBook.Location = new Point(640, 12);
            btnBook.Size = new Size(180, 60);
            btnBook.Text = "예매하기";
            btnBook.UseVisualStyleBackColor = false;
            btnBook.Click += btnBook_Click;
            btnBook.Name = "btnBook";
            btnBook.TabIndex = 6;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblConn, lblMessage });
            statusStrip1.Location = new Point(0, 786);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(860, 24);
            statusStrip1.TabIndex = 20;
            //
            // lblConn
            //
            lblConn.Name = "lblConn";
            lblConn.Text = "● 연결하는 중…";
            //
            // lblMessage
            //
            lblMessage.BorderSides = ToolStripStatusLabelBorderSides.Left;
            lblMessage.Spring = true;
            lblMessage.TextAlign = ContentAlignment.MiddleLeft;
            lblMessage.Name = "lblMessage";
            lblMessage.Text = "";
            //
            // timer1
            //
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            //
            // CinemaForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(860, 810);
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(lvShows);
            Controls.Add(lblShow);
            Controls.Add(seatMap1);
            Controls.Add(pnlFree);
            Controls.Add(lblFree);
            Controls.Add(pnlMine);
            Controls.Add(lblMine);
            Controls.Add(pnlHeld);
            Controls.Add(lblHeld);
            Controls.Add(pnlSold);
            Controls.Add(lblSold);
            Controls.Add(pnlPay);
            Controls.Add(statusStrip1);
            Font = new Font("맑은 고딕", 10F);
            MinimumSize = new Size(800, 700);
            Name = "CinemaForm";
            Text = "25 영화관 좌석 예매";
            FormClosed += CinemaForm_FormClosed;
            Load += CinemaForm_Load;
            ((System.ComponentModel.ISupportInitialize)numTeens).EndInit();
            pnlPay.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ColumnHeader colTime;
        private ColumnHeader colTitle;
        private ColumnHeader colRating;
        private ColumnHeader colHall;
        private ColumnHeader colLeft;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private ListView lvShows;
        private Label lblShow;
        private SeatMap seatMap1;
        private Panel pnlFree;
        private Label lblFree;
        private Panel pnlMine;
        private Label lblMine;
        private Panel pnlHeld;
        private Label lblHeld;
        private Panel pnlSold;
        private Label lblSold;
        private Panel pnlPay;
        private Label lblSeats;
        private Label lblTeens;
        private NumericUpDown numTeens;
        private Label lblPrice;
        private Label lblTime;
        private Label lblTotal;
        private Button btnBook;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblConn;
        private ToolStripStatusLabel lblMessage;
        private System.Windows.Forms.Timer timer1;
    }
}
