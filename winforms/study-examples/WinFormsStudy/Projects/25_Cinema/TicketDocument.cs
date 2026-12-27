using System.Drawing.Printing;

namespace WinFormsStudy.Projects
{
    // 예매표 한 장. PrintDocument를 상속해서 OnPrintPage에 그리면 미리 보기와 실제 인쇄가 같은 그림을 쓴다.
    public class TicketDocument : PrintDocument
    {
        readonly CinemaTicket _ticket;

        public TicketDocument(CinemaTicket ticket)
        {
            _ticket = ticket;
            DocumentName = $"예매표 {ticket.BookingNo}";
        }

        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);
            var g = e.Graphics!;
            var box = new Rectangle(e.MarginBounds.X, e.MarginBounds.Y, Math.Min(420, e.MarginBounds.Width), 330);   // 단위: 1/100 인치
            g.DrawRectangle(Pens.Black, box);

            using var title = new Font("맑은 고딕", 20F, FontStyle.Bold);
            using var big = new Font("맑은 고딕", 15F, FontStyle.Bold);
            using var normal = new Font("맑은 고딕", 11F);
            float x = box.X + 20, y = box.Y + 18, width = box.Width - 40;

            void Line(string text, Font font, float space = 6)
            {
                var size = g.MeasureString(text, font, (int)width);   // 길면 자동으로 줄이 바뀌므로 높이를 재서 내려감
                g.DrawString(text, font, Brushes.Black, new RectangleF(x, y, width, size.Height));
                y += size.Height + space;
            }

            Line(_ticket.Title, title);
            Line($"{_ticket.StartsAt:yyyy년 M월 d일 (ddd) HH:mm}", big);
            Line($"{_ticket.Hall}   {string.Join(", ", _ticket.Seats)}", big, 14);
            g.DrawLine(Pens.Gray, x, y, x + width, y);
            y += 12;
            Line($"관람 등급  {_ticket.Rating}", normal);
            Line($"어른 {_ticket.Adults}명 · 청소년 {_ticket.Teens}명", normal);
            Line($"결제 금액  {_ticket.Total:N0}원", normal);
            Line($"예매 번호  {_ticket.BookingNo}", normal);
        }
    }
}
