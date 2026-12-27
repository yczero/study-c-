using System.Net.Http.Json;
using System.Text.Json;

namespace WinFormsStudy.Projects
{
    // 서버(cinema/python/api.py)가 주는 JSON 모양 그대로. seats_left ↔ SeatsLeft 는 자동 변환.
    public record CinemaShow(int Id, string Title, string Rating, int Minutes, string Hall, int RowsN, int ColsN,
                             DateTime StartsAt, bool Closed, int SeatsLeft);
    public record CinemaSeat(string Seat, string State, int? SecondsLeft);   // State: mine / held / sold
    public record CinemaTicket(string BookingNo, string Title, string Hall, string Rating, DateTime StartsAt,
                               List<string> Seats, int Adults, int Teens, int Total);
    public record CinemaEvent(string Type, int ShowId, DateOnly Date);

    // 서버가 "안 돼요"라고 한 이유를 그대로 담는다
    public class CinemaApiException(string message) : Exception(message);

    // 서버와 이야기하는 곳. 24번 CafeApi와 같은 구조예요 (예제마다 폴더 하나로 읽을 수 있게 따로 둠).
    public sealed class CinemaApi : IDisposable
    {
        static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        };

        readonly HttpClient _http;   // 보통 요청: 5초 안에 대답이 없으면 포기
        readonly HttpClient _sse;    // 알림: 계속 열어 두므로 시간 제한 없음
        readonly Guid _client = Guid.NewGuid();   // 이 창의 번호. 서버는 이것으로 "내가 잡은 좌석"을 구별한다

        public CinemaApi(string server = "http://127.0.0.1:8200")
        {
            _http = new HttpClient { BaseAddress = new Uri(server), Timeout = TimeSpan.FromSeconds(5) };
            _sse = new HttpClient { BaseAddress = new Uri(server), Timeout = Timeout.InfiniteTimeSpan };
        }

        public Task<List<CinemaShow>> GetShowsAsync(DateOnly date) =>
            SendAsync<List<CinemaShow>>(HttpMethod.Get, $"/api/shows?date={date:yyyy-MM-dd}");

        public Task<List<CinemaSeat>> GetSeatsAsync(int showId, DateOnly date) =>
            SendAsync<List<CinemaSeat>>(HttpMethod.Get, $"/api/shows/{showId}/seats?date={date:yyyy-MM-dd}&client={_client}");

        public Task<List<CinemaSeat>> HoldAsync(int showId, DateOnly date, string seat) =>
            SendAsync<List<CinemaSeat>>(HttpMethod.Post, $"/api/shows/{showId}/hold", new { date, client = _client, seat });

        // seat이 null이면 이 창이 잡은 좌석 전부 놓기
        public Task<List<CinemaSeat>> ReleaseAsync(int showId, DateOnly date, string? seat = null) =>
            SendAsync<List<CinemaSeat>>(HttpMethod.Post, $"/api/shows/{showId}/release", new { date, client = _client, seat });

        public Task<CinemaTicket> BookAsync(int showId, DateOnly date, IEnumerable<string> seats, int teens) =>
            SendAsync<CinemaTicket>(HttpMethod.Post, $"/api/shows/{showId}/book", new { date, client = _client, seats, teens });

        async Task<T> SendAsync<T>(HttpMethod method, string url, object? body = null)
        {
            using var request = new HttpRequestMessage(method, url);
            if (body != null) request.Content = JsonContent.Create(body, options: Json);
            try
            {
                using var response = await _http.SendAsync(request);
                if (response.IsSuccessStatusCode)
                    return (await response.Content.ReadFromJsonAsync<T>(Json))!;
                throw new CinemaApiException(await ReadDetailAsync(response));
            }
            catch (HttpRequestException)
            {
                throw new CinemaApiException("서버에 연결할 수 없어요. 영화관 서버(uvicorn, 8200번)가 켜져 있나요?");
            }
            catch (TaskCanceledException)
            {
                throw new CinemaApiException("서버가 대답하지 않아요. 잠시 후 다시 해 보세요.");
            }
        }

        // 서버 오류는 {"detail": "C7 좌석은 방금 다른 분이 골랐어요."} 모양
        static async Task<string> ReadDetailAsync(HttpResponseMessage response)
        {
            try
            {
                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                if (doc.RootElement.TryGetProperty("detail", out var d) && d.ValueKind == JsonValueKind.String)
                    return d.GetString()!;
            }
            catch (JsonException) { }
            return $"요청을 처리하지 못했어요. ({(int)response.StatusCode})";
        }

        // 실시간 알림 받기 (SSE). 끊기면 3초 뒤 다시 연결, 창을 닫을 때(ct 취소)까지 계속.
        public async Task ListenAsync(Action<CinemaEvent> onEvent, Action<bool> onConnection, CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    using var response = await _sse.GetAsync("/api/events", HttpCompletionOption.ResponseHeadersRead, ct);
                    response.EnsureSuccessStatusCode();
                    onConnection(true);
                    using var reader = new StreamReader(await response.Content.ReadAsStreamAsync(ct));
                    while (true)
                    {
                        // 서버는 15초마다 ": ping"을 보낸다. 40초 동안 조용하면 끊긴 것으로 본다
                        using var quiet = CancellationTokenSource.CreateLinkedTokenSource(ct);
                        quiet.CancelAfter(TimeSpan.FromSeconds(40));
                        string? line = await reader.ReadLineAsync(quiet.Token);
                        if (line is null) break;
                        if (!line.StartsWith("data: ")) continue;
                        if (JsonSerializer.Deserialize<CinemaEvent>(line["data: ".Length..], Json) is { } e) onEvent(e);
                    }
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex) when (ex is HttpRequestException or IOException or OperationCanceledException)
                {
                    // 서버가 꺼졌거나 네트워크 문제 → 아래에서 기다렸다가 다시 연결
                }

                onConnection(false);
                try { await Task.Delay(3000, ct); }
                catch (OperationCanceledException) { break; }
            }
        }

        public void Dispose()
        {
            _http.Dispose();
            _sse.Dispose();
        }
    }
}
