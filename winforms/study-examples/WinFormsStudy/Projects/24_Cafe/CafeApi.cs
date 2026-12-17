using System.Net.Http.Json;
using System.Text.Json;

namespace WinFormsStudy.Projects
{
    // 서버(파이썬 api.py)가 주는 JSON 모양 그대로. 이름은 snake_case(menu_id) ↔ PascalCase(MenuId)로 자동 변환.
    public record CafeMenuItem(int Id, string Category, string Name, int Price, int Stock, bool SoldOut, bool HasOptions, bool Available);
    public record CafeOrderItem(string Name, string? Size, int Shots, int Qty, int LineTotal);
    public record CafeOrder(int Id, int OrderNo, string Status, int Total, DateTime CreatedAt, List<CafeOrderItem> Items);
    public record PlacedOrder(int Id, int OrderNo, int Total);
    public record CafeEvent(string Type, int? OrderId, int? OrderNo, string? Status);

    // 장바구니 한 줄. 금액은 화면에 보여 주기만 하고, 진짜 금액은 서버가 DB 가격으로 다시 계산해요.
    public class CafeCartLine(CafeMenuItem menu, string? size, int shots, int qty)
    {
        public CafeMenuItem Menu { get; } = menu;
        public string? Size { get; } = size;     // R / L, 옵션 없는 메뉴는 null
        public int Shots { get; } = shots;
        public int Qty { get; set; } = qty;

        public int UnitPrice => Menu.Price + (Size == "L" ? 500 : 0) + Shots * 500;
        public int Total => UnitPrice * Qty;
        public string OptionText => Size is null ? "" : (Size == "L" ? "큰 사이즈" : "보통") + (Shots > 0 ? $" · 샷+{Shots}" : "");
        public bool SameAs(CafeMenuItem m, string? size, int shots) => Menu.Id == m.Id && Size == size && Shots == shots;
    }

    // 서버가 "안 돼요"라고 한 이유(detail)를 그대로 담아 화면에 보여 준다
    public class CafeApiException(string message, int status = 0) : Exception(message)
    {
        public int Status { get; } = status;   // 0 = 서버에 닿지도 못함, 409 = 재고 · 상태 충돌
    }

    // ★ 서버와 이야기하는 곳은 이 클래스뿐이에요. 화면(폼)은 HTTP나 JSON을 몰라도 돼요.
    //   - 보통 요청: HttpClient + JSON  (GetFromJsonAsync 대신 직접 보내서 오류 글자를 꺼내 보여 줌)
    //   - 실시간 알림: GET /api/events 를 열어 두고 한 줄씩 읽기 (SSE)
    public sealed class CafeApi : IDisposable
    {
        public const string DefaultServer = "http://127.0.0.1:8100";

        static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        };

        readonly HttpClient _http;   // 보통 요청: 5초 안에 대답이 없으면 포기
        readonly HttpClient _sse;    // 알림: 연결을 계속 열어 두므로 시간 제한 없음

        public CafeApi(string server = DefaultServer)
        {
            _http = new HttpClient { BaseAddress = new Uri(server), Timeout = TimeSpan.FromSeconds(5) };
            _sse = new HttpClient { BaseAddress = new Uri(server), Timeout = Timeout.InfiniteTimeSpan };
        }

        public Task<List<CafeMenuItem>> GetMenuAsync() => SendAsync<List<CafeMenuItem>>(HttpMethod.Get, "/api/menu");

        public Task<PlacedOrder> PlaceOrderAsync(IEnumerable<CafeCartLine> cart) =>
            SendAsync<PlacedOrder>(HttpMethod.Post, "/api/orders",
                new { items = cart.Select(l => new { menu_id = l.Menu.Id, qty = l.Qty, size = l.Size, shots = l.Shots }) });

        public Task<List<CafeOrder>> GetOrdersAsync(params string[] statuses) =>
            SendAsync<List<CafeOrder>>(HttpMethod.Get, "/api/orders?status=" + string.Join(",", statuses));

        public Task SetStatusAsync(int orderId, string status) =>
            SendAsync<JsonElement>(HttpMethod.Patch, $"/api/orders/{orderId}", new { status });

        async Task<T> SendAsync<T>(HttpMethod method, string url, object? body = null)
        {
            using var request = new HttpRequestMessage(method, url);
            if (body != null) request.Content = JsonContent.Create(body, options: Json);

            HttpResponseMessage response;
            try
            {
                response = await _http.SendAsync(request);
            }
            catch (HttpRequestException)
            {
                throw new CafeApiException("서버에 연결할 수 없어요. 카페 서버(uvicorn)가 켜져 있나요?");
            }
            catch (TaskCanceledException)
            {
                throw new CafeApiException("서버가 대답하지 않아요. 잠시 후 다시 해 보세요.");
            }

            using (response)
            {
                if (response.IsSuccessStatusCode)
                    return (await response.Content.ReadFromJsonAsync<T>(Json))!;
                throw new CafeApiException(await ReadDetailAsync(response), (int)response.StatusCode);
            }
        }

        // 서버 오류는 {"detail": "아이스티 재고가 2개뿐이에요."} 모양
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

        // 실시간 알림 받기. 끊기면 3초 뒤에 다시 연결하고, ct가 취소될 때(창을 닫을 때)까지 계속한다.
        // UI 스레드에서 부르면 await 뒤도 UI 스레드라서, onEvent 안에서 컨트롤을 바로 만져도 돼요.
        public async Task ListenAsync(Action<CafeEvent> onEvent, Action<bool> onConnection, CancellationToken ct)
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
                        // 서버는 15초마다 ": ping"을 보낸다. 40초 동안 한 줄도 없으면 끊긴 것으로 보고 다시 연결
                        using var quiet = CancellationTokenSource.CreateLinkedTokenSource(ct);
                        quiet.CancelAfter(TimeSpan.FromSeconds(40));
                        string? line = await reader.ReadLineAsync(quiet.Token);
                        if (line is null) break;                      // 서버가 연결을 닫음
                        if (!line.StartsWith("data: ")) continue;     // 빈 줄, ": ping" 같은 주석
                        var e = JsonSerializer.Deserialize<CafeEvent>(line["data: ".Length..], Json);
                        if (e != null) onEvent(e);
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
