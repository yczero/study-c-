using System.ComponentModel;
using System.Drawing.Printing;

namespace WinFormsStudy.Projects
{
    // 처방전 한 장
    public class PrescriptionDocument(HospitalStore store, Visit visit) : PrintDocument
    {
        protected override void OnPrintPage(PrintPageEventArgs e)
        {
            base.OnPrintPage(e);
            var g = e.Graphics!;
            var area = e.MarginBounds;   // 여백 안쪽 (단위 1/100 인치)
            var p = store.PatientOf(visit.PatientId);
            var d = HospitalStore.Doctors.First(x => x.Name == visit.Doctor);
            using var title = new Font("맑은 고딕", 22F, FontStyle.Bold);
            using var bold = new Font("맑은 고딕", 11F, FontStyle.Bold);
            using var normal = new Font("맑은 고딕", 11F);
            using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            g.DrawString("처  방  전", title, Brushes.Black, new RectangleF(area.X, area.Y, area.Width, 50), center);
            float y = area.Y + 70;
            foreach (var line in new[] { $"환자   {p.Name} ({p.Gender}, {p.Birth:yyyy-MM-dd})", $"날짜   {visit.Time:yyyy년 M월 d일}", $"의사   {d.Dept} {d.Name}" })
            {
                g.DrawString(line, normal, Brushes.Black, area.X, y);
                y += 26;
            }
            y += 14;

            int[] widths = [area.Width * 40 / 100, area.Width * 15 / 100, area.Width * 15 / 100, area.Width * 15 / 100, area.Width * 15 / 100];
            void Row(string[] cells, Font font, Brush back)
            {
                float x = area.X;
                for (int i = 0; i < cells.Length; i++)
                {
                    var cell = new RectangleF(x, y, widths[i], 32);
                    g.FillRectangle(back, cell);
                    g.DrawRectangle(Pens.Gray, cell.X, cell.Y, cell.Width, cell.Height);
                    g.DrawString(cells[i], font, Brushes.Black, cell, center);
                    x += widths[i];
                }
                y += 32;
            }
            Row(["약", "한 번", "하루", "며칠", "모두"], bold, Brushes.Gainsboro);
            // shortcut: 한 장만 찍는다 (A4에 약 24줄쯤), 약이 더 많아지면 e.HasMorePages로 나누기
            foreach (var r in visit.Rx) Row([r.Drug, $"{r.Dose}알", $"{r.Times}번", $"{r.Days}일", $"{r.Total}알"], normal, Brushes.White);
            g.DrawString(store.Data.Settings.HospitalName, bold, Brushes.Black, new RectangleF(area.X, y + 30, area.Width, 30), center);
            g.DrawString("연습용 프로그램이 만든 문서예요. 진짜 처방전이 아니에요.", normal, Brushes.Gray, new RectangleF(area.X, y + 60, area.Width, 30), center);
        }
    }

    // 미리 보기 창. PrintPreviewDialog 대신 PrintPreviewControl을 직접 넣어서 원하는 단추만 둔다.
    public partial class PrescriptionDialog : Form
    {
        readonly PrintDocument _document;

        public PrescriptionDialog(PrintDocument document)
        {
            InitializeComponent();
            _document = document;
            preview1.Document = document;
            FormClosed += (_, _) => document.Dispose();
        }

        private void trkZoom_ValueChanged(object? sender, EventArgs e) => preview1.Zoom = trkZoom.Value / 100.0;   // 넣으면 AutoZoom은 저절로 꺼짐

        private void btnPrint_Click(object? sender, EventArgs e)
        {
            printDialog1.Document = _document;
            if (printDialog1.ShowDialog(this) != DialogResult.OK) return;
            try { _document.Print(); }
            catch (Exception ex) when (ex is InvalidPrinterException or Win32Exception)
            {
                MessageBox.Show(this, "인쇄할 수 없어요. 프린터를 확인해 주세요.\n" + ex.Message, "인쇄", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
