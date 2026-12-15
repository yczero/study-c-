using System.Text.Encodings.Web;
using System.Text.Json;

namespace WinFormsStudy.Projects
{
    // 19. 지뢰찾기의 규칙과 저장. 화면 코드는 하나도 없다. (Button, Color 같은 건 MinesweeperForm.cs에만)
    //
    //   MineLevel   : 난이도 (줄 수, 칸 수, 지뢰 수)
    //   MineCell    : 칸 하나의 상태 (덮임, 깃발, 물음표, 열림)
    //   MineBoard   : 게임 판. 열기(Open) · 표시(ToggleMark) · 주변 한꺼번에 열기(Chord)
    //   MineRecords : 난이도별 최고 기록 (초) 저장

    public record MineLevel(string Name, int Rows, int Cols, int Mines)
    {
        public static readonly MineLevel[] All =
        [
            new("초급", 9, 9, 10),
            new("중급", 16, 16, 40),
            new("고급", 16, 30, 99),
        ];

        public override string ToString() => $"{Name}  {Cols}×{Rows} · 지뢰 {Mines}";   // 콤보박스에 보이는 글자
    }

    public enum MineCell { Hidden, Flagged, Question, Open }

    public class MineBoard
    {
        readonly bool[,] _mines;
        readonly int[,] _adjacent;     // 주변 8칸의 지뢰 수 (지뢰를 놓은 뒤 한 번만 계산)
        readonly MineCell[,] _cells;
        readonly Random _random;
        int _openCount;

        public MineBoard(MineLevel level, Random? random = null)
        {
            Level = level;
            _mines = new bool[level.Rows, level.Cols];
            _adjacent = new int[level.Rows, level.Cols];
            _cells = new MineCell[level.Rows, level.Cols];   // 기본값 Hidden
            _random = random ?? Random.Shared;
        }

        public MineLevel Level { get; }
        public int Rows => Level.Rows;
        public int Cols => Level.Cols;
        public bool Started { get; private set; }    // 첫 칸을 열었나 (지뢰는 이때 놓음)
        public bool IsLost { get; private set; }
        public bool IsWon { get; private set; }
        public bool IsOver => IsLost || IsWon;
        public int FlagCount { get; private set; }
        public int MinesLeft => Level.Mines - FlagCount;   // 화면 왼쪽 위 숫자 (깃발을 많이 꽂으면 음수도 됨)
        public (int R, int C)? Exploded { get; private set; }   // 밟은 지뢰

        public MineCell State(int r, int c) => _cells[r, c];
        public bool IsMine(int r, int c) => _mines[r, c];
        public int Adjacent(int r, int c) => _adjacent[r, c];

        // 칸 열기. 화면이 다시 그려야 할 칸 목록을 돌려준다.
        public List<(int R, int C)> Open(int r, int c)
        {
            var changed = new List<(int R, int C)>();
            if (IsOver || _cells[r, c] is MineCell.Flagged or MineCell.Open) return changed;

            if (!Started)
            {
                PlaceMines(r, c);   // 첫 클릭 뒤에 지뢰를 놓아서 첫 칸은 절대 지뢰가 아님
                Started = true;
            }

            if (_mines[r, c])
            {
                _cells[r, c] = MineCell.Open;
                IsLost = true;
                Exploded = (r, c);
                changed.Add((r, c));
                return changed;
            }

            // 0인 칸은 주변 칸도 열어야 한다. 재귀로 하면 고급 판(480칸)에서 호출이 너무 깊어질 수 있어서 Queue로.
            var queue = new Queue<(int R, int C)>();
            queue.Enqueue((r, c));
            while (queue.Count > 0)
            {
                var (cr, cc) = queue.Dequeue();
                if (_cells[cr, cc] is MineCell.Open or MineCell.Flagged) continue;

                _cells[cr, cc] = MineCell.Open;
                _openCount++;
                changed.Add((cr, cc));

                if (_adjacent[cr, cc] == 0)
                    foreach (var n in Neighbors(cr, cc))
                        if (_cells[n.R, n.C] is MineCell.Hidden or MineCell.Question) queue.Enqueue(n);
            }

            if (_openCount == Rows * Cols - Level.Mines) IsWon = true;
            return changed;
        }

        // 열린 숫자 칸을 누름 → 주변 깃발 수가 숫자와 같으면 나머지 주변 칸을 한꺼번에 연다.
        public List<(int R, int C)> Chord(int r, int c)
        {
            var changed = new List<(int R, int C)>();
            if (IsOver || _cells[r, c] != MineCell.Open || _adjacent[r, c] == 0) return changed;

            int flags = Neighbors(r, c).Count(n => _cells[n.R, n.C] == MineCell.Flagged);
            if (flags != _adjacent[r, c]) return changed;

            foreach (var n in Neighbors(r, c))
            {
                changed.AddRange(Open(n.R, n.C));
                if (IsOver) break;   // 깃발을 잘못 꽂았으면 여기서 지뢰를 밟음
            }
            return changed;
        }

        // 오른쪽 클릭: 덮임 → 깃발 → 물음표 → 덮임
        public void ToggleMark(int r, int c)
        {
            if (IsOver) return;
            switch (_cells[r, c])
            {
                case MineCell.Hidden: _cells[r, c] = MineCell.Flagged; FlagCount++; break;
                case MineCell.Flagged: _cells[r, c] = MineCell.Question; FlagCount--; break;
                case MineCell.Question: _cells[r, c] = MineCell.Hidden; break;
            }
        }

        // 주변 8칸 (판 밖은 빼고)
        public IEnumerable<(int R, int C)> Neighbors(int r, int c)
        {
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                {
                    int nr = r + dr, nc = c + dc;
                    if ((dr != 0 || dc != 0) && nr >= 0 && nr < Rows && nc >= 0 && nc < Cols)
                        yield return (nr, nc);
                }
        }

        void PlaceMines(int safeR, int safeC)
        {
            // 첫 칸과 그 주변 8칸은 비워 둔다 → 첫 클릭에 넓게 열려서 시작하기 좋음
            var candidates = new List<(int R, int C)>();
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    if (Math.Abs(r - safeR) > 1 || Math.Abs(c - safeC) > 1) candidates.Add((r, c));

            // 섞어서 앞에서부터 지뢰 수만큼 (Fisher–Yates를 앞부분만)
            for (int i = 0; i < Level.Mines; i++)
            {
                int j = _random.Next(i, candidates.Count);
                (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
                _mines[candidates[i].R, candidates[i].C] = true;
            }

            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    _adjacent[r, c] = Neighbors(r, c).Count(n => _mines[n.R, n.C]);
        }
    }

    // 난이도 이름 → 최고 기록(초). 예: { "초급": 41, "중급": 172 }
    public static class MineRecords
    {
        public static readonly string DefaultFile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinFormsStudy", "minesweeper-best.json");

        static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,   // "초급"이 초급로 안 바뀌게
        };

        public static Dictionary<string, int> Load(string path) =>
            File.Exists(path) ? JsonSerializer.Deserialize<Dictionary<string, int>>(File.ReadAllText(path), JsonOptions) ?? new() : new();

        public static void Save(string path, Dictionary<string, int> records)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, JsonSerializer.Serialize(records, JsonOptions));
        }
    }
}
