using System.ComponentModel;
using System.Drawing.Printing;

namespace WinFormsStudy.Projects
{
    // 25. 영화관 좌석 예매
    //
    //   dtpDate · lvShows : 날짜와 상영표
    //   seatMap1          : 직접 그린 좌석표 (SeatMap.cs)
    //   pnlPay            : 고른 좌석 · 청소년 수 · 금액 · 남은 시간 · 예매
    //
    // 좌석을 누르는 순간 서버에 "5분만 잡아 주세요"라고 한다. 다른 창에는 바로 회색으로 보인다.
    // 화면은 서버가 준 좌석표를 그대로 그릴 뿐, 스스로 "잡혔다"고 정하지 않아요.
    public partial class CinemaForm : Form
    {
        const int Adult = 14000, Teen = 11000;   // 화면 표시용. 진짜 금액은 서버가 다시 계산

        readonly CinemaApi _api = new();
        readonly CancellationTokenSource _closing = new();
        CinemaShow? _show;            // 지금 보고 있는 상영
        DateOnly _date;               // 그 상영의 날짜
        List<string> _mine = [];      // 내가 잡은 좌석
        DateTime? _nextExpiry;        // 가장 먼저 풀리는 좌석의 시각 (내 것 · 남의 것 모두)
        DateTime? _myExpiry;
        bool _busy;                   // 서버 대답을 기다리는 중에 또 누르는 것 막기

        public CinemaForm()
        {
            InitializeComponent();
            dtpDate.MinDate = DateTime.Today;
            dtpDate.MaxDate = DateTime.Today.AddDays(6);
            _date = DateOnly.FromDateTime(DateTime.Today);
            pnlFree.BackColor = SeatMap.ColorOf(null);
            pnlMine.BackColor = SeatMap.ColorOf("mine");
            pnlHeld.BackColor = SeatMap.ColorOf("held");
            pnlSold.BackColor = SeatMap.ColorOf("sold");
            seatMap1.SeatClicked += seatMap1_SeatClicked;
            ShowSeats([]);
        }

        private async void CinemaForm_Load(object? sender, EventArgs e)
        {
            await ReloadShowsAsync();
            _ = _api.ListenAsync(OnServerEvent, OnConnectionChanged, _closing.Token);   // 창을 닫을 때까지 계속 듣기
        }

        // ---- 서버 알림 ----

        async void OnServerEvent(CinemaEvent e)
        {
            if (e.Date != _date) return;
            if (e.ShowId == _show?.Id) await ReloadSeatsAsync();
            await ReloadShowsAsync();   // 남은 좌석 수
        }

        async void OnConnectionChanged(bool connected)
        {
            if (IsDisposed) return;
            lblConn.Text = connected ? "● 서버 연결됨" : "● 서버 연결 끊김 — 다시 연결하는 중…";
            lblConn.ForeColor = connected ? Color.SeaGreen : Color.Firebrick;
            if (!connected) return;
            await ReloadShowsAsync();   // 끊긴 동안 놓친 것이 있을 수 있어서 다시 읽기
            await ReloadSeatsAsync();
        }

        // ---- 상영표 ----

        private async void dtpDate_ValueChanged(object? sender, EventArgs e)
        {
            await LeaveShowAsync();
            _date = DateOnly.FromDateTime(dtpDate.Value);
            await ReloadShowsAsync();
        }

        async Task ReloadShowsAsync()
        {
            var date = _date;
            List<CinemaShow> shows;
            try { shows = await _api.GetShowsAsync(date); }
            catch (CinemaApiException ex) { ShowMessage(ex.Message); return; }
            if (IsDisposed || date != _date) return;   // 기다리는 사이 날짜를 바꿨으면 늦게 온 대답은 버림

            lvShows.BeginUpdate();
            // 줄 수가 같으면 글자만 바꾼다. 다시 만들면 고른 줄이 풀려 버림
            if (lvShows.Items.Count != shows.Count)
            {
                lvShows.Items.Clear();
                foreach (var _ in shows) lvShows.Items.Add(new ListViewItem(["", "", "", "", ""]));
            }
            for (int i = 0; i < shows.Count; i++)
            {
                var (s, item) = (shows[i], lvShows.Items[i]);
                string[] texts = [s.StartsAt.ToString("HH:mm"), s.Title, s.Rating, $"{s.Hall} · {s.Minutes}분",
                                  s.Closed ? "상영 시작" : s.SeatsLeft == 0 ? "매진" : $"{s.SeatsLeft} / {s.RowsN * s.ColsN}석"];
                for (int c = 0; c < texts.Length; c++) item.SubItems[c].Text = texts[c];
                item.ForeColor = s.Closed ? Color.Gray : Color.Black;
                item.Tag = s;
            }
            lvShows.EndUpdate();
        }

        private async void lvShows_ItemSelectionChanged(object? sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (!e.IsSelected || e.Item?.Tag is not CinemaShow show || show.Id == _show?.Id) return;
            await LeaveShowAsync();
            if (e.Item.Tag is not CinemaShow now || !e.Item.Selected) return;   // 기다리는 사이 다른 줄을 눌렀으면 그쪽이 처리
            _show = now;
            lblShow.Text = $"{now.Title}   {now.StartsAt:M월 d일 (ddd) HH:mm}   {now.Hall}";
            seatMap1.SetHall(now.RowsN, now.ColsN);
            ShowMessage(now.Closed ? "이미 시작한 상영이라 예매할 수 없어요." : "좌석을 누르면 5분 동안 잡아 둬요.");
            await ReloadSeatsAsync();
        }

        // 다른 상영이나 날짜로 옮길 때: 잡아 둔 좌석을 놓고 좌석표를 비운다
        async Task LeaveShowAsync()
        {
            var (show, date, had) = (_show, _date, _mine.Count > 0);
            _show = null;
            lblShow.Text = "위에서 상영을 고르세요";
            seatMap1.SetHall(0, 0);
            ShowSeats([]);
            if (show is null || !had) return;
            try { await _api.ReleaseAsync(show.Id, date); }
            catch (CinemaApiException ex) { ShowMessage(ex.Message); }   // 못 놓아도 5분 뒤에는 저절로 풀림
        }

        // ---- 좌석 ----

        async Task ReloadSeatsAsync()
        {
            if (_show is not { } show) return;
            var date = _date;
            try
            {
                var seats = await _api.GetSeatsAsync(show.Id, date);
                if (!IsDisposed && show.Id == _show?.Id && date == _date) ShowSeats(seats);
            }
            catch (CinemaApiException ex) { ShowMessage(ex.Message); }
        }

        void ShowSeats(List<CinemaSeat> seats)
        {
            seatMap1.SetSeats(seats);
            _mine = seats.Where(s => s.State == "mine").Select(s => s.Seat)
                         .OrderBy(s => s[0]).ThenBy(s => int.Parse(s[1..])).ToList();
            _nextExpiry = After(seats.Min(s => s.SecondsLeft));
            _myExpiry = After(seats.Where(s => s.State == "mine").Min(s => s.SecondsLeft));
            numTeens.Maximum = _mine.Count;   // 좌석 수보다 많이 못 고르게
            ShowPayment();

            // 서버는 "몇 초 남음"으로 알려 준다 → 내 컴퓨터 시계가 틀려도 상관없음
            static DateTime? After(int? seconds) => seconds is { } s ? DateTime.UtcNow.AddSeconds(s + 1) : null;
        }

        private async void seatMap1_SeatClicked(string seat)
        {
            if (_busy || _show is not { } show) return;
            _busy = true;
            var date = _date;
            try
            {
                var seats = _mine.Contains(seat) ? await _api.ReleaseAsync(show.Id, date, seat)
                                                 : await _api.HoldAsync(show.Id, date, seat);
                if (!IsDisposed && show.Id == _show?.Id && date == _date)
                {
                    ShowSeats(seats);
                    ShowMessage("");
                }
            }
            catch (CinemaApiException ex)
            {
                ShowMessage(ex.Message);
                await ReloadSeatsAsync();
            }
            finally { _busy = false; }
        }

        // ---- 결제 칸 ----

        private void numTeens_ValueChanged(object? sender, EventArgs e) => ShowPayment();

        void ShowPayment()
        {
            int teens = (int)numTeens.Value, adults = _mine.Count - teens;
            lblSeats.Text = _mine.Count == 0 ? "고른 좌석이 없어요" : $"{string.Join(", ", _mine)}  ({_mine.Count}석)";
            lblTotal.Text = $"{adults * Adult + teens * Teen:N0}원";
            btnBook.Enabled = _mine.Count > 0;
            ShowTimeLeft();
        }

        void ShowTimeLeft()
        {
            if (_myExpiry is not { } end) { lblTime.Text = ""; return; }
            var left = end - DateTime.UtcNow;
            if (left < TimeSpan.Zero) left = TimeSpan.Zero;
            lblTime.Text = $"남은 시간 {left:m\\:ss}";
            lblTime.ForeColor = left.TotalSeconds < 60 ? Color.Firebrick : Color.DimGray;
        }

        // 1초마다: 남은 시간 표시. 누군가의 5분이 끝나면 서버에서 좌석표를 다시 읽는다
        private async void timer1_Tick(object? sender, EventArgs e)
        {
            ShowTimeLeft();
            if (_nextExpiry is not { } next || DateTime.UtcNow < next) return;
            _nextExpiry = null;
            bool hadMine = _mine.Count > 0;
            await ReloadSeatsAsync();
            await ReloadShowsAsync();
            if (hadMine && _mine.Count == 0) ShowMessage("5분이 지나서 좌석이 풀렸어요. 다시 골라 주세요.");
        }

        private async void btnBook_Click(object? sender, EventArgs e)
        {
            if (_busy || _show is not { } show) return;
            var (date, seats, teens) = (_date, _mine.ToList(), (int)numTeens.Value);
            if (MessageBox.Show(this, $"{lblShow.Text}\n좌석  {string.Join(", ", seats)}\n금액  {lblTotal.Text}\n\n예매할까요?",
                    "예매 확인", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return;

            _busy = true;
            btnBook.Enabled = false;
            CinemaTicket ticket;
            try
            {
                ticket = await _api.BookAsync(show.Id, date, seats, teens);
            }
            catch (CinemaApiException ex)
            {
                MessageBox.Show(this, ex.Message, "예매하지 못했어요", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await ReloadSeatsAsync();
                return;
            }
            finally { _busy = false; }

            await ReloadSeatsAsync();
            ShowMessage($"예매 완료 — {ticket.BookingNo}");
            if (MessageBox.Show(this, $"예매 번호  {ticket.BookingNo}\n좌석  {string.Join(", ", ticket.Seats)}\n금액  {ticket.Total:N0}원\n\n예매표를 미리 볼까요? (인쇄도 할 수 있어요)",
                    "예매 완료", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes) PreviewTicket(ticket);
        }

        void PreviewTicket(CinemaTicket ticket)
        {
            using var document = new TicketDocument(ticket);
            using var preview = new PrintPreviewDialog { Document = document, Width = 700, Height = 700, StartPosition = FormStartPosition.CenterParent };
            try { preview.ShowDialog(this); }
            catch (Exception ex) when (ex is InvalidPrinterException or Win32Exception)   // 프린터가 하나도 없는 컴퓨터
            {
                MessageBox.Show(this, "인쇄할 수 없어요. 프린터를 확인해 주세요.\n" + ex.Message, "인쇄");
            }
        }

        void ShowMessage(string text)
        {
            if (!IsDisposed) lblMessage.Text = text;
        }

        private async void CinemaForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            timer1.Stop();
            _closing.Cancel();
            try
            {
                if (_show is { } show && _mine.Count > 0) await _api.ReleaseAsync(show.Id, _date);   // 잡은 좌석 놓고 나가기
            }
            catch (CinemaApiException) { }   // 못 놓아도 5분 뒤에는 저절로 풀림
            finally { _api.Dispose(); }
        }
    }
}
