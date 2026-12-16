using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace WinFormsStudy.Projects
{
    // 20. 미니 그림판의 그림 도구와 기능. 폼(PaintForm)은 마우스와 메뉴만 맡고, 실제로 그리는 건 여기서.
    //
    //   PaintTool    : 도구 종류
    //   PaintShapes  : 두 점 → 사각형, 도형 그리기
    //   FloodFiller  : 채우기 (같은 색으로 이어진 영역 칠하기)
    //   UndoHistory  : 실행 취소 · 다시 실행 (그림을 통째로 복사해 둠)

    public enum PaintTool { Pen, Line, Rectangle, Ellipse, Eraser, Fill }

    public static class PaintShapes
    {
        // 어느 방향으로 끌어도 (왼쪽 위 → 오른쪽 아래) 사각형이 되게
        public static Rectangle MakeRect(Point a, Point b) =>
            Rectangle.FromLTRB(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y));

        // 끝이 둥근 펜. 굵은 선을 이어 그려도 이음매가 매끄럽다.
        public static Pen MakePen(Color color, int width) => new(color, width)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round,
        };

        // 직선 · 사각형 · 원. 마우스를 끄는 동안(미리 보기)과 뗐을 때(진짜 그림) 둘 다 이걸 쓴다.
        public static void DrawShape(Graphics g, PaintTool tool, Point start, Point end, Color color, int width, bool filled)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = MakePen(color, width);
            Rectangle rect = MakeRect(start, end);

            switch (tool)
            {
                case PaintTool.Line:
                    g.DrawLine(pen, start, end);
                    break;
                case PaintTool.Rectangle when filled:
                    using (var brush = new SolidBrush(color)) g.FillRectangle(brush, rect);
                    break;
                case PaintTool.Rectangle:
                    g.DrawRectangle(pen, rect);
                    break;
                case PaintTool.Ellipse when filled:
                    using (var brush = new SolidBrush(color)) g.FillEllipse(brush, rect);
                    break;
                case PaintTool.Ellipse:
                    g.DrawEllipse(pen, rect);
                    break;
            }
        }
    }

    public static class FloodFiller
    {
        // start 칸과 같은 색으로 이어진 칸을 모두 color로 바꾼다. 바꾼 칸 수를 돌려준다.
        //
        // GetPixel/SetPixel은 한 점마다 아주 느려서(800×500 = 40만 번) LockBits로 그림 전체를
        // int 배열로 한 번에 꺼내고, 배열에서 칠한 다음, 한 번에 되돌려 넣는다.
        public static int Fill(Bitmap bitmap, Point start, Color color)
        {
            int w = bitmap.Width, h = bitmap.Height;
            if (start.X < 0 || start.Y < 0 || start.X >= w || start.Y >= h) return 0;

            var area = new Rectangle(0, 0, w, h);
            BitmapData data = bitmap.LockBits(area, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            try
            {
                // Stride = 한 줄의 바이트 수. 32bpp라서 보통 w * 4와 같다.
                int stride = data.Stride / 4;
                var pixels = new int[stride * h];
                Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);

                int target = pixels[start.Y * stride + start.X];
                int replacement = color.ToArgb();
                if (target == replacement) return 0;   // 이미 그 색이면 할 일 없음 (안 막으면 끝없이 돎)

                int count = 0;
                var stack = new Stack<Point>();
                stack.Push(start);
                while (stack.Count > 0)
                {
                    Point p = stack.Pop();
                    int row = p.Y * stride;

                    // 한 줄에서 왼쪽 끝을 찾고, 오른쪽으로 가면서 칠한다 (점 하나씩보다 훨씬 적게 Push)
                    int x = p.X;
                    while (x > 0 && pixels[row + x - 1] == target) x--;

                    bool upAdded = false, downAdded = false;
                    for (; x < w && pixels[row + x] == target; x++)
                    {
                        pixels[row + x] = replacement;
                        count++;

                        if (p.Y > 0)
                        {
                            bool same = pixels[row - stride + x] == target;
                            if (same && !upAdded) stack.Push(new Point(x, p.Y - 1));
                            upAdded = same;
                        }
                        if (p.Y < h - 1)
                        {
                            bool same = pixels[row + stride + x] == target;
                            if (same && !downAdded) stack.Push(new Point(x, p.Y + 1));
                            downAdded = same;
                        }
                    }
                }

                Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
                return count;
            }
            finally
            {
                bitmap.UnlockBits(data);   // 예외가 나도 꼭 풀어 줘야 그림을 다시 쓸 수 있음
            }
        }
    }

    // 그림을 바꾸기 직전마다 통째로 복사해서 쌓아 둔다. 800×500이면 한 장에 약 1.6MB라서 최대 30장까지만.
    public sealed class UndoHistory : IDisposable
    {
        readonly int _limit;
        readonly List<Bitmap> _undo = new();   // 마지막이 가장 최근
        readonly Stack<Bitmap> _redo = new();

        public UndoHistory(int limit = 30) => _limit = limit;

        public bool CanUndo => _undo.Count > 0;
        public bool CanRedo => _redo.Count > 0;

        // 바꾸기 전 그림을 기억. 새로 그리면 "다시 실행"할 것은 사라진다.
        public void Save(Bitmap current)
        {
            _undo.Add(new Bitmap(current));
            if (_undo.Count > _limit)
            {
                _undo[0].Dispose();   // 가장 오래된 것 버리기 (Stack은 바닥을 못 빼서 List를 씀)
                _undo.RemoveAt(0);
            }
            ClearRedo();
        }

        // 돌려받은 그림은 이제 부른 쪽 것. current는 다시 실행용으로 복사해 둔다.
        public Bitmap Undo(Bitmap current)
        {
            Bitmap previous = _undo[^1];
            _undo.RemoveAt(_undo.Count - 1);
            _redo.Push(new Bitmap(current));
            return previous;
        }

        public Bitmap Redo(Bitmap current)
        {
            Bitmap next = _redo.Pop();
            _undo.Add(new Bitmap(current));
            return next;
        }

        public void Clear()
        {
            foreach (var b in _undo) b.Dispose();
            _undo.Clear();
            ClearRedo();
        }

        void ClearRedo()
        {
            while (_redo.Count > 0) _redo.Pop().Dispose();
        }

        public void Dispose() => Clear();
    }
}
