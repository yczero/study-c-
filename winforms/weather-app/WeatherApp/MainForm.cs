using System.Text.Json;

namespace WeatherApp;

// 화면 전체. 디자이너 없이 코드로 배치한다.
public class MainForm : Form
{
    static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(10) };
    readonly WeatherClient _client = new(Http);

    readonly TextBox _search = new() { PlaceholderText = "도시 검색 (예: 서울, 부산, Tokyo)", BorderStyle = BorderStyle.FixedSingle, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11f) };
    readonly Button _searchBtn = new() { Text = "검색", Width = 64, Height = 30, FlatStyle = FlatStyle.Flat };
    readonly Button _themeBtn = new() { Width = 40, Height = 30, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Emoji", 11f) };
    readonly Label _status = new() { AutoSize = true, Margin = new Padding(4, 6, 0, 0) };
    readonly Label _city = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 14f), Margin = new Padding(0, 12, 0, 0) };
    readonly Label _big = new() { AutoSize = true, Font = new Font("Segoe UI Emoji", 40f) };
    readonly Label _desc = new() { AutoSize = true, Font = new Font("Segoe UI", 11f) };
    readonly FlowLayoutPanel _hours = new() { Dock = DockStyle.Fill, WrapContents = false, AutoScroll = true };
    readonly FlowLayoutPanel _days = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };

    AppSettings _settings = SettingsStore.Load(SettingsStore.DefaultPath);
    Theme _theme = Theme.Light;
    bool _busy;
    Place? _place; // 지금 보고 있는 도시 (자동 새로고침용)

    // 10분마다 새로고침. Open-Meteo 데이터가 15분 간격으로 갱신돼서 더 자주는 의미 없음.
    readonly System.Windows.Forms.Timer _refresh = new() { Interval = 10 * 60 * 1000 };

    public MainForm()
    {
        Text = "날씨";
        Size = new Size(480, 800);
        MinimumSize = new Size(380, 600);
        Font = new Font("Segoe UI", 10f);
        StartPosition = FormStartPosition.CenterScreen;

        var top = new TableLayoutPanel { ColumnCount = 3, Dock = DockStyle.Fill, AutoSize = true };
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        top.Controls.Add(_search, 0, 0);
        top.Controls.Add(_searchBtn, 1, 0);
        top.Controls.Add(_themeBtn, 2, 0);

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(16) };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // 검색줄
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // 상태
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // 도시
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // 큰 온도
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // 설명
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // "시간별"
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 136));  // 시간별 카드
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));       // "주간"
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // 주간 목록
        root.Controls.Add(top);
        root.Controls.Add(_status);
        root.Controls.Add(_city);
        root.Controls.Add(_big);
        root.Controls.Add(_desc);
        root.Controls.Add(SectionTitle("시간별"));
        root.Controls.Add(_hours);
        root.Controls.Add(SectionTitle("주간"));
        root.Controls.Add(_days);
        Controls.Add(root);

        _searchBtn.Click += async (_, _) => await SearchAsync(_search.Text);
        _search.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true; // "띵" 소리 막기
            await SearchAsync(_search.Text);
        };
        _themeBtn.Click += (_, _) =>
        {
            _settings = _settings with { Dark = !_settings.Dark };
            ApplyTheme();
            SaveSettings();
        };
        _days.SizeChanged += (_, _) => FitDayRows();
        _refresh.Tick += async (_, _) =>
        {
            if (_place is not null) await SearchAsync(_place.Name, _place);
        };
        _refresh.Start();
        FormClosed += (_, _) => _refresh.Dispose();

        ApplyTheme();
        _search.Text = _settings.City;
        Shown += async (_, _) => await SearchAsync(_settings.City);
    }

    static Label SectionTitle(string text) =>
        new() { Text = text, AutoSize = true, Font = new Font("Segoe UI Semibold", 11f), Margin = new Padding(0, 16, 0, 8), Tag = "sub" };

    // known이 있으면 자동 새로고침: 도시 검색을 건너뛰고, 입력 중인 글자를 방해하지 않게 조용히 받아온다.
    async Task SearchAsync(string query, Place? known = null)
    {
        query = query.Trim();
        if (_busy || query.Length == 0) return; // 불러오는 중 연타 무시
        bool silent = known is not null;
        _busy = true;
        if (!silent)
        {
            _search.Enabled = _searchBtn.Enabled = false;
            _status.Text = "불러오는 중…";
        }
        try
        {
            var place = known ?? await _client.FindPlaceAsync(query);
            if (place is null)
            {
                _status.Text = $"'{query}' 도시를 찾을 수 없어요";
                return;
            }
            var forecast = await _client.GetForecastAsync(place);
            ShowForecast(place, forecast);
            _place = place;
            _status.Text = $"업데이트 {DateTime.Now:HH:mm} · 10분마다 자동 새로고침";
            _settings = _settings with { City = place.Name };
            SaveSettings();
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            _status.Text = "인터넷 연결을 확인해 주세요";
        }
        catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            _status.Text = "날씨 정보를 읽지 못했어요";
        }
        finally
        {
            _busy = false;
            if (!silent)
            {
                _search.Enabled = _searchBtn.Enabled = true;
                _search.Focus();
            }
        }
    }

    void ShowForecast(Place place, Forecast f)
    {
        var (icon, text) = WeatherCodes.Describe(f.Now.Code, f.Now.IsDay);
        _city.Text = string.IsNullOrEmpty(place.Country) ? place.Name : $"{place.Name}, {place.Country}";
        _big.Text = $"{icon} {WeatherCodes.Deg(f.Now.Temp)}";
        _desc.Text = $"{text} · 체감 {WeatherCodes.Deg(f.Now.Feels)} · 습도 {f.Now.Humidity}%";

        ReplaceChildren(_hours, f.Hours.Select(h => (Control)new HourCard(h, _theme)));

        double weekMin = f.Days.Count > 0 ? f.Days.Min(d => d.Min) : 0;
        double weekMax = f.Days.Count > 0 ? f.Days.Max(d => d.Max) : 0;
        ReplaceChildren(_days, f.Days.Select((d, i) => (Control)new DayRow(d, i == 0, weekMin, weekMax, _theme)));
        FitDayRows();
    }

    static void ReplaceChildren(Control panel, IEnumerable<Control> items)
    {
        panel.SuspendLayout();
        var old = panel.Controls.Cast<Control>().ToList();
        panel.Controls.Clear();
        old.ForEach(c => c.Dispose());
        panel.Controls.AddRange(items.ToArray());
        panel.ResumeLayout();
    }

    void FitDayRows()
    {
        var w = _days.ClientSize.Width - (_days.VerticalScroll.Visible ? 4 : 0);
        foreach (Control c in _days.Controls) c.Width = w;
    }

    void ApplyTheme()
    {
        _theme = _settings.Dark ? Theme.Dark : Theme.Light;
        _themeBtn.Text = _settings.Dark ? "☀️" : "🌙";
        ApplyTo(this);
    }

    void ApplyTo(Control c)
    {
        c.BackColor = _theme.Back;
        c.ForeColor = (string?)c.Tag == "sub" || c == _status ? _theme.SubText : _theme.Text;
        switch (c)
        {
            case Button b:
                b.BackColor = _theme.Card;
                b.FlatAppearance.BorderSize = 0;
                break;
            case TextBox t:
                t.BackColor = _theme.Card;
                break;
            case HourCard h:
                h.Theme = _theme;
                h.Invalidate();
                break;
            case DayRow d:
                d.Theme = _theme;
                d.Invalidate();
                break;
        }
        foreach (Control child in c.Controls) ApplyTo(child);
    }

    void SaveSettings()
    {
        try { SettingsStore.Save(SettingsStore.DefaultPath, _settings); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* 저장 실패해도 앱은 계속 */ }
    }
}
