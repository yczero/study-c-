using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace WinFormsStudy.Projects
{
    // 20. 미니 프로젝트: 미니 그림판
    //
    //   menuStrip1  : 파일(새로 만들기 · 열기 · 저장 · 다른 이름으로 저장 · 끝내기), 편집(실행 취소 · 다시 실행 · 모두 지우기)
    //   toolStrip1  : 도구 6개 (한 번에 하나만 눌림) + 실행 취소 · 다시 실행
    //   pnlSide     : 색 팔레트(코드로 만듦) · 지금 색 · 다른 색… · 굵기 · 도형 속 채우기
    //   picCanvas   : 그림. Bitmap(_image)에 직접 그리고 PictureBox는 보여 주기만 한다.
    //
    // 그림은 두 겹이에요.
    //   1) _image (진짜 그림)      : 펜 · 지우개 · 채우기, 그리고 마우스를 뗀 순간의 도형
    //   2) Paint 이벤트 (미리 보기) : 도형을 끄는 동안. _image는 안 건드리고 화면에만 그렸다가 지움
    public partial class PaintForm : Form
    {
        static readonly Color[] Palette =
        [
            Color.Black, Color.DimGray, Color.Silver, Color.White,
            Color.FromArgb(237, 28, 36), Color.FromArgb(255, 127, 39), Color.FromArgb(255, 201, 14), Color.FromArgb(34, 177, 76),
            Color.FromArgb(0, 162, 232), Color.FromArgb(63, 72, 204), Color.FromArgb(163, 73, 164), Color.FromArgb(185, 122, 87),
            Color.FromArgb(255, 174, 201), Color.FromArgb(181, 230, 29), Color.FromArgb(153, 217, 234), Color.FromArgb(200, 191, 231),
        ];
        static readonly Size DefaultImageSize = new(800, 500);

        readonly UndoHistory _history = new();
        readonly Dictionary<ToolStripButton, PaintTool> _toolButtons;
        Bitmap _image = new(1, 1);
        PaintTool _tool = PaintTool.Pen;
        Color _color = Color.Black;
        int _size = 4;

        bool _drawing;          // 마우스 왼쪽을 누르고 있는 중
        Point _start, _last, _current;
        string? _filePath;      // null = 아직 저장 안 한 새 그림
        bool _dirty;            // 마지막 저장 뒤에 바뀌었나

        public PaintForm()
        {
            InitializeComponent();

            // 도구 버튼 → 도구. 버튼 6개가 이벤트 하나(Tool_Click)를 같이 쓰고, 이 표로 어느 도구인지 찾는다.
            _toolButtons = new()
            {
                [btnPen] = PaintTool.Pen,
                [btnLine] = PaintTool.Line,
                [btnRect] = PaintTool.Rectangle,
                [btnEllipse] = PaintTool.Ellipse,
                [btnEraser] = PaintTool.Eraser,
                [btnFill] = PaintTool.Fill,
            };

            BuildPalette();
            SetColor(Color.Black);
            SetTool(PaintTool.Pen);
            trbSize.Value = _size;
            NewImage(DefaultImageSize);
        }

        // ---- 그림 바꾸기 (새로 · 열기 · 실행 취소) ----

        void NewImage(Size size)
        {
            var bitmap = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bitmap)) g.Clear(Color.White);
            ReplaceImage(bitmap);
            _history.Clear();
            _filePath = null;
            SetDirty(false);
            lblStatus.Text = "새 그림";
        }

        // 보여 주는 그림을 바꾸고, 전 그림은 Dispose (Bitmap은 메모리를 많이 써서 꼭 정리)
        void ReplaceImage(Bitmap bitmap)
        {
            Bitmap old = _image;
            _image = bitmap;
            picCanvas.Image = bitmap;
            picCanvas.Size = bitmap.Size;
            old.Dispose();
            lblImageSize.Text = $"{bitmap.Width} × {bitmap.Height}";
            UpdateUndoButtons();
        }

        void SetDirty(bool dirty)
        {
            _dirty = dirty;
            string name = _filePath is null ? "제목 없음" : Path.GetFileName(_filePath);
            Text = $"20 미니 그림판 - {name}{(dirty ? " *" : "")}";   // 바뀌었으면 제목에 *
        }

        void UpdateUndoButtons()
        {
            mnuUndo.Enabled = btnUndo.Enabled = _history.CanUndo;
            mnuRedo.Enabled = btnRedo.Enabled = _history.CanRedo;
        }

        // ---- 도구 · 색 · 굵기 ----

        private void Tool_Click(object? sender, EventArgs e)
        {
            if (sender is ToolStripButton button && _toolButtons.TryGetValue(button, out var tool)) SetTool(tool);
        }

        void SetTool(PaintTool tool)
        {
            _tool = tool;
            foreach (var (button, t) in _toolButtons) button.Checked = t == tool;   // 라디오 버튼처럼 하나만 눌림
            picCanvas.Cursor = tool == PaintTool.Fill ? Cursors.Hand : Cursors.Cross;
            chkFill.Enabled = tool is PaintTool.Rectangle or PaintTool.Ellipse;
        }

        // 색 칸 16개를 코드로 만든다. 모두 같은 Click 이벤트, 색은 칸의 BackColor에 들어 있음.
        void BuildPalette()
        {
            flpPalette.SuspendLayout();
            foreach (Color color in Palette)
            {
                var swatch = new Panel
                {
                    BackColor = color,
                    Size = new Size(30, 30),
                    Margin = new Padding(2),
                    BorderStyle = BorderStyle.FixedSingle,
                    Cursor = Cursors.Hand,
                };
                swatch.Click += Swatch_Click;
                toolTip1.SetToolTip(swatch, $"R {color.R}, G {color.G}, B {color.B}");
                flpPalette.Controls.Add(swatch);
            }
            flpPalette.ResumeLayout();
        }

        private void Swatch_Click(object? sender, EventArgs e)
        {
            if (sender is Panel swatch) SetColor(swatch.BackColor);
        }

        void SetColor(Color color)
        {
            _color = color;
            pnlCurrentColor.BackColor = color;
        }

        // 지금 색 칸이나 "다른 색…"을 누르면 색 대화상자
        private void PickColor_Click(object? sender, EventArgs e)
        {
            colorDialog1.Color = _color;
            if (colorDialog1.ShowDialog(this) == DialogResult.OK) SetColor(colorDialog1.Color);
        }

        private void trbSize_ValueChanged(object? sender, EventArgs e)
        {
            _size = trbSize.Value;
            lblSize.Text = $"{_size} px";
        }

        // ---- 마우스로 그리기 ----

        private void picCanvas_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            if (_tool == PaintTool.Fill)
            {
                if (!new Rectangle(Point.Empty, _image.Size).Contains(e.Location)) return;
                if (_image.GetPixel(e.X, e.Y).ToArgb() == _color.ToArgb()) return;   // 이미 같은 색

                _history.Save(_image);
                int count = FloodFiller.Fill(_image, e.Location, _color);
                AfterChange($"{count:N0}개 점을 칠했어요.");
                return;
            }

            _history.Save(_image);   // 그리기 전 그림을 기억해 둬야 실행 취소가 됨
            _drawing = true;
            _start = _last = _current = e.Location;

            if (_tool is PaintTool.Pen or PaintTool.Eraser)
            {
                // 클릭만 하고 안 움직여도 점이 찍히게 (길이 0인 선은 안 그려짐)
                using var g = Graphics.FromImage(_image);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var brush = new SolidBrush(StrokeColor);
                g.FillEllipse(brush, e.X - _size / 2f, e.Y - _size / 2f, _size, _size);
                picCanvas.Invalidate();
            }
        }

        private void picCanvas_MouseMove(object? sender, MouseEventArgs e)
        {
            bool inside = e.X >= 0 && e.Y >= 0 && e.X < _image.Width && e.Y < _image.Height;
            lblPos.Text = inside ? $"{e.X}, {e.Y}" : "";
            if (!_drawing) return;

            if (_tool is PaintTool.Pen or PaintTool.Eraser)
            {
                // 지난 위치 → 지금 위치로 짧은 선. 마우스가 빨리 움직여도 끊기지 않음.
                using var g = Graphics.FromImage(_image);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var pen = PaintShapes.MakePen(StrokeColor, _size);
                g.DrawLine(pen, _last, e.Location);
                _last = e.Location;
            }
            else
            {
                _current = e.Location;   // 도형은 미리 보기만 (picCanvas_Paint)
            }
            picCanvas.Invalidate();
        }

        private void picCanvas_MouseUp(object? sender, MouseEventArgs e)
        {
            if (!_drawing || e.Button != MouseButtons.Left) return;
            _drawing = false;

            if (_tool is PaintTool.Line or PaintTool.Rectangle or PaintTool.Ellipse)
            {
                using var g = Graphics.FromImage(_image);   // 이제 진짜 그림에 그린다
                PaintShapes.DrawShape(g, _tool, _start, e.Location, _color, _size, chkFill.Checked);
            }
            AfterChange("");
        }

        // 도형을 끄는 동안의 미리 보기. PictureBox가 Image를 먼저 그린 다음 이 이벤트가 온다.
        private void picCanvas_Paint(object? sender, PaintEventArgs e)
        {
            if (_drawing && _tool is PaintTool.Line or PaintTool.Rectangle or PaintTool.Ellipse)
                PaintShapes.DrawShape(e.Graphics, _tool, _start, _current, _color, _size, chkFill.Checked);
        }

        Color StrokeColor => _tool == PaintTool.Eraser ? Color.White : _color;

        void AfterChange(string status)
        {
            picCanvas.Invalidate();
            SetDirty(true);
            UpdateUndoButtons();
            lblStatus.Text = status;
        }

        // ---- 편집 메뉴 ----

        private void Undo_Click(object? sender, EventArgs e)
        {
            if (_drawing || !_history.CanUndo) return;
            ReplaceImage(_history.Undo(_image));
            SetDirty(true);
            lblStatus.Text = "실행 취소";
        }

        private void Redo_Click(object? sender, EventArgs e)
        {
            if (_drawing || !_history.CanRedo) return;
            ReplaceImage(_history.Redo(_image));
            SetDirty(true);
            lblStatus.Text = "다시 실행";
        }

        private void mnuClear_Click(object? sender, EventArgs e)
        {
            _history.Save(_image);
            using (var g = Graphics.FromImage(_image)) g.Clear(Color.White);
            AfterChange("모두 지웠어요. Ctrl+Z로 되돌릴 수 있어요.");
        }

        // ---- 파일 메뉴 ----

        private void mnuNew_Click(object? sender, EventArgs e)
        {
            if (ConfirmDiscard()) NewImage(DefaultImageSize);
        }

        private void mnuOpen_Click(object? sender, EventArgs e)
        {
            if (!ConfirmDiscard() || openFileDialog1.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                // Image.FromFile은 프로그램이 끝날 때까지 파일을 잠가서, Stream으로 읽고 새 Bitmap에 복사한다.
                using var stream = File.OpenRead(openFileDialog1.FileName);
                using var loaded = Image.FromStream(stream);
                var bitmap = new Bitmap(loaded.Width, loaded.Height, PixelFormat.Format32bppArgb);
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);   // 투명한 PNG도 흰 바탕 위에
                    g.DrawImage(loaded, 0, 0, loaded.Width, loaded.Height);
                }

                ReplaceImage(bitmap);
                _history.Clear();
                UpdateUndoButtons();
                _filePath = openFileDialog1.FileName;
                SetDirty(false);
                lblStatus.Text = "열었어요.";
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                MessageBox.Show(this, $"그림을 열지 못했어요.\n{ex.Message}", "열기 실패", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void mnuSave_Click(object? sender, EventArgs e) => Save();

        private void mnuSaveAs_Click(object? sender, EventArgs e) => SaveAs();

        private void mnuExit_Click(object? sender, EventArgs e) => Close();   // → PaintForm_FormClosing에서 확인

        bool Save() => _filePath is null ? SaveAs() : SaveTo(_filePath);

        bool SaveAs()
        {
            saveFileDialog1.FileName = _filePath is null ? "그림.png" : Path.GetFileName(_filePath);
            return saveFileDialog1.ShowDialog(this) == DialogResult.OK && SaveTo(saveFileDialog1.FileName);
        }

        bool SaveTo(string path)
        {
            // 확장자로 저장 형식 고르기
            ImageFormat format = Path.GetExtension(path).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => ImageFormat.Jpeg,
                ".bmp" => ImageFormat.Bmp,
                _ => ImageFormat.Png,
            };

            try
            {
                _image.Save(path, format);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ExternalException)
            {
                // ExternalException = GDI+가 내는 오류 ("GDI+에서 일반 오류가 발생했습니다")
                MessageBox.Show(this, $"저장하지 못했어요.\n{ex.Message}", "저장 실패", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            _filePath = path;
            SetDirty(false);
            lblStatus.Text = $"저장했어요: {path}";
            return true;
        }

        // 저장 안 한 그림이 있으면 물어본다. true = 계속해도 됨, false = 취소
        bool ConfirmDiscard()
        {
            if (!_dirty) return true;

            var answer = MessageBox.Show(this, "바뀐 그림을 저장할까요?", "미니 그림판",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            return answer switch
            {
                DialogResult.Yes => Save(),     // 저장 대화상자에서 취소하면 false → 계속 안 함
                DialogResult.No => true,
                _ => false,
            };
        }

        // X 버튼, Alt+F4, 끝내기 메뉴 모두 여기로 온다
        private void PaintForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!ConfirmDiscard()) e.Cancel = true;
        }

        private void PaintForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            picCanvas.Image = null;
            _image.Dispose();
            _history.Dispose();
        }
    }
}
