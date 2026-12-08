using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace WinFormsStudy.Examples
{
    // 10. 마우스 이벤트 + 그리기
    //   MouseDown(누름) → MouseMove(끄는 중) → MouseUp(뗌)
    //   그림은 Bitmap(메모리 속 도화지)에 그리고, PictureBox가 그 Bitmap을 보여 준다.
    //   → 창을 가렸다 다시 보여도 그림이 안 사라짐 (OnPaint에 직접 그리면 매번 다시 그려야 함)
    // 디자이너에서 볼 것: picCanvas의 Dock = Fill, Cursor = Cross / 폼 아래 colorDialog1, saveFileDialog1
    public partial class Ex10Paint : Form
    {
        Bitmap _bitmap = new(1, 1);
        Point? _last;              // 직전 마우스 위치 (null = 안 그리는 중)
        Color _color = Color.Black;

        public Ex10Paint()
        {
            InitializeComponent();
            EnsureBitmapSize();
        }

        private void picCanvas_MouseDown(object? sender, MouseEventArgs e)
        {
            _last = e.Location;
            DrawLine(e.Location, e);   // 클릭만 해도 점이 찍히게
        }

        private void picCanvas_MouseMove(object? sender, MouseEventArgs e)
        {
            if (_last == null) return;   // 버튼 안 누르고 움직이는 중
            DrawLine(e.Location, e);
        }

        private void picCanvas_MouseUp(object? sender, MouseEventArgs e) => _last = null;

        void DrawLine(Point to, MouseEventArgs e)
        {
            Color color = e.Button == MouseButtons.Right ? Color.White : _color;   // 오른쪽 버튼 = 지우개
            int width = e.Button == MouseButtons.Right ? trkWidth.Value * 4 : trkWidth.Value;

            using var g = Graphics.FromImage(_bitmap);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(color, width)
            {
                StartCap = LineCap.Round,   // 선 끝을 둥글게 → 이어 그린 선이 매끄러움
                EndCap = LineCap.Round,
            };
            g.DrawLine(pen, _last!.Value, to);
            _last = to;
            picCanvas.Invalidate();   // "다시 그려 주세요" → PictureBox가 바뀐 Bitmap을 보여 줌
        }

        private void btnColor_Click(object? sender, EventArgs e)
        {
            colorDialog1.Color = _color;
            if (colorDialog1.ShowDialog(this) == DialogResult.OK)
            {
                _color = colorDialog1.Color;
                pnlColor.BackColor = _color;   // 미리보기 네모
            }
        }

        private void trkWidth_Scroll(object? sender, EventArgs e) => lblWidth.Text = $"굵기 {trkWidth.Value}";

        private void btnClear_Click(object? sender, EventArgs e)
        {
            using var g = Graphics.FromImage(_bitmap);
            g.Clear(Color.White);
            picCanvas.Invalidate();
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                _bitmap.Save(saveFileDialog1.FileName, ImageFormat.Png);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Runtime.InteropServices.ExternalException)
            {
                MessageBox.Show(this, $"저장하지 못했어요.\n{ex.Message}", "저장 실패", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 창을 키우면 도화지도 키우기 (그려 둔 그림은 옮겨 담기)
        private void picCanvas_Resize(object? sender, EventArgs e) => EnsureBitmapSize();

        void EnsureBitmapSize()
        {
            int w = Math.Max(picCanvas.Width, _bitmap.Width);
            int h = Math.Max(picCanvas.Height, _bitmap.Height);
            if (w == _bitmap.Width && h == _bitmap.Height) return;

            var bigger = new Bitmap(Math.Max(1, w), Math.Max(1, h));
            using (var g = Graphics.FromImage(bigger))
            {
                g.Clear(Color.White);
                g.DrawImage(_bitmap, 0, 0);
            }
            _bitmap.Dispose();
            _bitmap = bigger;
            picCanvas.Image = _bitmap;
        }
    }
}
