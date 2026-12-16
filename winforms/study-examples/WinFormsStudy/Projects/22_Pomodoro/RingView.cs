using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace WinFormsStudy.Projects
{
    // 22. 원형 진행 링. Control을 물려받아 OnPaint에서 전부 직접 그린다 (UserControl처럼 안에 컨트롤을 넣지 않음).
    //
    //   회색 바탕 원 + 진행만큼 색칠한 호(arc) + 가운데 큰 글자(남은 시간) + 작은 글자(모드)
    //   속성을 바꾸면 Invalidate() → 다음 그리기 때 OnPaint가 다시 불린다.
    public class RingView : Control
    {
        double _progress;
        Color _ringColor = Color.Tomato;
        string _centerText = "25:00";
        string _subText = "집중";

        public RingView()
        {
            // 깜빡임 없이: 화면 밖 그림에 다 그린 다음 한 번에 보여 주기 + 크기가 바뀌면 다시 그리기
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        // 0 ~ 1
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double Progress
        {
            get => _progress;
            set { _progress = Math.Clamp(value, 0, 1); Invalidate(); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color RingColor
        {
            get => _ringColor;
            set { _ringColor = value; Invalidate(); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CenterText
        {
            get => _centerText;
            set { if (_centerText == value) return; _centerText = value; Invalidate(); }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SubText
        {
            get => _subText;
            set { if (_subText == value) return; _subText = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            // 정사각형으로 맞추고, 선 굵기의 반만큼 안쪽으로 (안 그러면 선의 바깥 절반이 잘림)
            int thickness = Math.Max(8, Math.Min(Width, Height) / 14);
            int size = Math.Min(Width, Height) - thickness - 2;
            if (size < 40) return;   // 너무 작으면 안 그림 (글꼴 크기가 0이 되면 오류)
            var rect = new Rectangle((Width - size) / 2, (Height - size) / 2, size, size);

            using (var track = new Pen(Color.FromArgb(230, 230, 230), thickness))
                g.DrawEllipse(track, rect);

            if (_progress > 0)
            {
                // 12시 방향(-90도)에서 시계 방향으로. 0도 = 3시 방향이라서 -90부터 시작.
                using var arc = new Pen(_ringColor, thickness) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawArc(arc, rect, -90, (float)(360 * _progress));
            }

            // 가운데 글자: 남은 시간은 크게, 모드는 작게
            using var big = new Font("맑은 고딕", size / 5.5f, FontStyle.Bold, GraphicsUnit.Pixel);
            using var small = new Font("맑은 고딕", size / 13f, FontStyle.Regular, GraphicsUnit.Pixel);
            using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var textBrush = new SolidBrush(Color.FromArgb(40, 40, 40));
            using var subBrush = new SolidBrush(_ringColor);

            var bigRect = new RectangleF(rect.X, rect.Y - size * 0.04f, rect.Width, rect.Height);
            var subRect = new RectangleF(rect.X, rect.Y + size * 0.2f, rect.Width, rect.Height);
            g.DrawString(_centerText, big, textBrush, bigRect, center);
            g.DrawString(_subText, small, subBrush, subRect, center);
        }
    }
}
