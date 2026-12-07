using System.Globalization;
using System.Text.Json;

namespace BudgetApp;

// 화면 전체. 디자이너 없이 코드로 배치한다.
public class MainForm : Form
{
    static readonly string SettingsPath = Path.Combine(Store.Folder, "settings.json");

    // ── 헤더 ──
    readonly Button _prev = new() { Text = "◀", Width = 40, Height = 34, FlatStyle = FlatStyle.Flat };
    readonly Button _next = new() { Text = "▶", Width = 40, Height = 34, FlatStyle = FlatStyle.Flat };
    readonly Label _monthLabel = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 16f), Margin = new Padding(8, 2, 8, 0) };
    readonly Button _themeBtn = new() { Width = 40, Height = 34, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Emoji", 11f) };

    // ── 입력 패널 ──
    readonly RadioButton _expense = new() { Text = "지출", Checked = true, AutoSize = true };
    readonly RadioButton _income = new() { Text = "수입", AutoSize = true };
    readonly DateTimePicker _date = new() { Format = DateTimePickerFormat.Long, Dock = DockStyle.Fill };
    readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat };
    readonly NumericUpDown _amount = new()
    {
        Maximum = 1_000_000_000, Increment = 1000, ThousandsSeparator = true, Dock = DockStyle.Fill,
        TextAlign = HorizontalAlignment.Right, Margin = new Padding(3, 3, 22, 3), // 오른쪽 22px = ErrorProvider 아이콘 자리
    };
    readonly TextBox _memo = new() { PlaceholderText = "메모 (선택)", Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle };
    readonly Button _addBtn = new() { Text = "추가", Dock = DockStyle.Top, Height = 38, FlatStyle = FlatStyle.Flat, Margin = new Padding(3, 12, 3, 3) };
    readonly ErrorProvider _errors = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };

    // ── 오른쪽: 카드, 차트, 표 ──
    readonly SummaryCard _incomeCard, _expenseCard, _balanceCard;
    readonly DonutChart _donut;
    readonly BarChart _bar;
    readonly DataGridView _grid = new();
    readonly BindingSource _source = new();   // 표와 데이터 사이의 연결고리
    readonly ContextMenuStrip _menu = new();

    readonly List<Entry> _all;
    DateOnly _month;   // 보고 있는 달의 1일
    bool _dark;
    Theme _theme;

    public MainForm()
    {
        Text = "가계부";
        Size = new Size(1100, 780);
        MinimumSize = new Size(920, 640);
        Font = new Font("Segoe UI", 10f);
        StartPosition = FormStartPosition.CenterScreen;
        AcceptButton = _addBtn;   // 입력 패널에서 Enter = 추가

        _dark = LoadDark();
        _theme = _dark ? Theme.Dark : Theme.Light;
        _incomeCard = new SummaryCard("이번 달 수입", _theme);
        _expenseCard = new SummaryCard("이번 달 지출", _theme);
        _balanceCard = new SummaryCard("잔액", _theme) { Margin = Padding.Empty };
        _donut = new DonutChart(_theme);
        _bar = new BarChart(_theme);

        var today = DateOnly.FromDateTime(DateTime.Today);
        _month = new DateOnly(today.Year, today.Month, 1);
        _all = Store.Load(Store.DefaultPath) ?? FirstRun(today);

        BuildLayout();
        SetupGrid();
        Wire();
        FillCategories();
        ApplyTheme();
        RefreshView();
    }

    List<Entry> FirstRun(DateOnly today)
    {
        var sample = Store.Sample(today);
        TrySave(sample);
        return sample;
    }

    void BuildLayout()
    {
        var header = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 5, Margin = new Padding(0, 0, 0, 12) };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); // 빈 칸이 남는 공간을 먹어서 🌙가 오른쪽 끝으로
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.Controls.Add(_prev, 0, 0);
        header.Controls.Add(_monthLabel, 1, 0);
        header.Controls.Add(_next, 2, 0);
        header.Controls.Add(_themeBtn, 4, 0);

        var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, Margin = new Padding(0, 0, 0, 12) };
        for (int i = 0; i < 3; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
        cards.Controls.AddRange([_incomeCard, _expenseCard, _balanceCard]);

        var kind = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 8) };
        kind.Controls.AddRange([_expense, _income]);

        var input = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(16), Tag = "card", Margin = new Padding(0, 0, 12, 0) };
        input.Controls.Add(new Label { Text = "새 내역", AutoSize = true, Font = new Font("Segoe UI Semibold", 11f), Margin = new Padding(0, 0, 0, 12) });
        input.Controls.Add(kind);
        foreach (var (label, control) in new (string, Control)[] { ("날짜", _date), ("분류", _category), ("금액", _amount), ("메모", _memo) })
        {
            input.Controls.Add(new Label { Text = label, AutoSize = true, Tag = "sub", Margin = new Padding(0, 6, 0, 2) });
            input.Controls.Add(control);
        }
        input.Controls.Add(_addBtn);
        for (int i = 0; i < input.Controls.Count; i++) input.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var charts = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Margin = Padding.Empty };
        charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        charts.Controls.AddRange([_donut, _bar]);

        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Margin = Padding.Empty };
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 230));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        right.Controls.Add(charts);
        right.Controls.Add(_grid);

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Margin = Padding.Empty };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 270));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.Controls.Add(input);
        body.Controls.Add(right);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(20) };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // 헤더
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));   // 카드
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // 본문
        root.Controls.AddRange([header, cards, body]);
        Controls.Add(root);
    }

    void SetupGrid()
    {
        _grid.Dock = DockStyle.Fill;
        _grid.AutoGenerateColumns = false;   // 칸은 아래에서 직접 정의
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToResizeRows = false;
        _grid.RowHeadersVisible = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.BorderStyle = BorderStyle.None;
        _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        _grid.EnableHeadersVisualStyles = false;   // 이걸 꺼야 헤더 색을 바꿀 수 있음
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        _grid.ColumnHeadersHeight = 38;
        _grid.RowTemplate.Height = 36;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.ContextMenuStrip = _menu;

        _grid.Columns.AddRange(
            Column(nameof(Entry.Date), "날짜", 22, "M월 d일 (ddd)"),
            Column(nameof(Entry.Kind), "구분", 12),
            Column(nameof(Entry.Category), "분류", 14),
            Column(nameof(Entry.Memo), "메모", 32),
            Column(nameof(Entry.Amount), "금액", 20));
        _grid.Columns[^1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        _grid.Columns[^1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        _grid.DataSource = _source;

        _menu.Items.Add("삭제", null, (_, _) => DeleteSelected());
    }

    static DataGridViewTextBoxColumn Column(string property, string header, float weight, string? format = null) => new()
    {
        DataPropertyName = property,   // Entry의 어느 속성을 보여줄지
        HeaderText = header,
        FillWeight = weight,
        SortMode = DataGridViewColumnSortMode.NotSortable,
        DefaultCellStyle = { Format = format, FormatProvider = new CultureInfo("ko-KR"), Padding = new Padding(8, 0, 8, 0) },
    };

    void Wire()
    {
        _prev.Click += (_, _) => { _month = _month.AddMonths(-1); RefreshView(); };
        _next.Click += (_, _) => { _month = _month.AddMonths(1); RefreshView(); };
        _themeBtn.Click += (_, _) => { _dark = !_dark; ApplyTheme(); SaveDark(); };
        _expense.CheckedChanged += (_, _) => FillCategories();   // 지출↔수입 바뀌면 분류 목록 교체
        _addBtn.Click += (_, _) => AddEntry();
        _amount.ValueChanged += (_, _) => _errors.SetError(_amount, "");

        // 표 값 바꿔 보여주기: Kind(Expense) → "지출", Amount → "-9,500" + 색
        _grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || _source[e.RowIndex] is not Entry entry || e.CellStyle is null) return;
            bool inc = entry.Kind == EntryKind.Income;
            switch (_grid.Columns[e.ColumnIndex].DataPropertyName)
            {
                case nameof(Entry.Kind):
                    e.Value = inc ? "수입" : "지출";
                    e.FormattingApplied = true;
                    break;
                case nameof(Entry.Amount):
                    e.Value = (inc ? "+" : "-") + entry.Amount.ToString("N0");
                    e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = inc ? _theme.Income : _theme.Expense;
                    e.FormattingApplied = true;
                    break;
            }
        };
        // 오른쪽 클릭한 줄을 먼저 선택해야 "삭제"가 그 줄에 적용됨
        _grid.CellMouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                _grid.CurrentCell = _grid.Rows[e.RowIndex].Cells[Math.Max(0, e.ColumnIndex)];
        };
        _grid.KeyDown += (_, e) => { if (e.KeyCode == Keys.Delete) DeleteSelected(); };
        _menu.Opening += (_, e) => e.Cancel = _source.Current is null;   // 빈 표에서는 메뉴 안 띄움
    }

    void FillCategories()
    {
        _category.Items.Clear();
        _category.Items.AddRange(_expense.Checked ? Categories.Expense : Categories.Income);
        _category.SelectedIndex = 0;
    }

    void AddEntry()
    {
        if (_amount.Value <= 0)
        {
            _errors.SetError(_amount, "금액을 입력하세요");
            _amount.Focus();
            return;
        }
        var entry = new Entry(DateOnly.FromDateTime(_date.Value), _income.Checked ? EntryKind.Income : EntryKind.Expense,
            (string)_category.SelectedItem!, _amount.Value, _memo.Text.Trim());
        _all.Add(entry);
        _month = new DateOnly(entry.Date.Year, entry.Date.Month, 1);   // 다른 달 날짜면 그 달로 이동
        TrySave(_all);
        RefreshView();
        _amount.Value = 0;
        _memo.Clear();
        _amount.Select(0, _amount.Text.Length);
        _amount.Focus();
    }

    void DeleteSelected()
    {
        if (_source.Current is not Entry entry) return;
        var ask = $"{entry.Date:M월 d일} {entry.Category} {Theme.Won(entry.Amount)} 내역을 삭제할까요?";
        if (MessageBox.Show(this, ask, "삭제", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        _all.Remove(entry);
        TrySave(_all);
        RefreshView();
    }

    void RefreshView()
    {
        var month = Ledger.Month(_all, _month.Year, _month.Month);
        var (income, expense, balance) = Ledger.Summary(month);

        _monthLabel.Text = $"{_month.Year}년 {_month.Month}월";
        _incomeCard.Amount = income;
        _expenseCard.Amount = expense;
        _balanceCard.Amount = balance;
        _donut.Data = Ledger.ByCategory(month);
        _bar.Values = Ledger.Daily(_all, _month.Year, _month.Month);
        _source.DataSource = month;   // 표는 BindingSource가 알아서 다시 그림
        PaintColors();
    }

    // 금액 색은 테마와 데이터 둘 다에 달려 있어서 따로 모음
    void PaintColors()
    {
        _incomeCard.AmountColor = _theme.Income;
        _expenseCard.AmountColor = _theme.Expense;
        _balanceCard.AmountColor = _balanceCard.Amount >= 0 ? _theme.Text : _theme.Expense;
        foreach (Control c in new Control[] { _incomeCard, _expenseCard, _balanceCard, _donut, _bar }) c.Invalidate();
    }

    void ApplyTheme()
    {
        _theme = _dark ? Theme.Dark : Theme.Light;
        _themeBtn.Text = _dark ? "☀️" : "🌙";
        ApplyTo(this, _theme.Back);
        PaintColors();
    }

    // 부모가 카드(Tag="card")면 그 안의 자식들도 카드색 배경
    void ApplyTo(Control c, Color background)
    {
        if ((c.Tag as string) == "card") background = _theme.Card;
        c.BackColor = background;
        c.ForeColor = (c.Tag as string) == "sub" ? _theme.SubText : _theme.Text;
        switch (c)
        {
            case Button b:
                b.BackColor = c == _addBtn ? _theme.Accent : _theme.Card;
                b.ForeColor = c == _addBtn ? Color.White : _theme.Text;
                b.FlatAppearance.BorderSize = 0;
                b.Cursor = Cursors.Hand;
                break;
            case TextBox or ComboBox or NumericUpDown:
                c.BackColor = _theme.Back;
                break;
            case SummaryCard s: s.Theme = _theme; break;
            case DonutChart d: d.Theme = _theme; break;
            case BarChart bc: bc.Theme = _theme; break;
            case DataGridView g:
                g.BackgroundColor = _theme.Card;
                g.GridColor = _theme.Back;   // 줄 사이 구분선
                g.DefaultCellStyle.BackColor = _theme.Card;
                g.DefaultCellStyle.ForeColor = _theme.Text;
                g.DefaultCellStyle.SelectionBackColor = _theme.Back;
                g.DefaultCellStyle.SelectionForeColor = _theme.Text;
                g.ColumnHeadersDefaultCellStyle.BackColor = _theme.Card;
                g.ColumnHeadersDefaultCellStyle.ForeColor = _theme.SubText;
                g.ColumnHeadersDefaultCellStyle.SelectionBackColor = _theme.Card;
                break;
        }
        foreach (Control child in c.Controls) ApplyTo(child, background);
    }

    void TrySave(List<Entry> entries)
    {
        try { Store.Save(Store.DefaultPath, entries); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"저장하지 못했어요. 앱을 닫으면 방금 내용이 사라질 수 있어요.\n\n{e.Message}", "저장 실패",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    static bool LoadDark()
    {
        try { return JsonDocument.Parse(File.ReadAllText(SettingsPath)).RootElement.GetProperty("Dark").GetBoolean(); }
        catch (Exception e) when (e is IOException or JsonException or KeyNotFoundException or InvalidOperationException) { return false; }
    }

    void SaveDark()
    {
        try { Directory.CreateDirectory(Store.Folder); File.WriteAllText(SettingsPath, JsonSerializer.Serialize(new { Dark = _dark })); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* 테마 저장 실패는 무시 */ }
    }
}
