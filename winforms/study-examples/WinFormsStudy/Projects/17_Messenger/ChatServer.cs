using System.Net;
using System.Net.Sockets;
using System.Text;

namespace WinFormsStudy.Projects
{
    // 메신저 서버 (화면 코드 없음).
    //
    //   Start → 접속 기다리기 반복 (AcceptLoopAsync)
    //            └ 한 명 들어올 때마다 그 사람 전용 읽기 반복 (HandleClientAsync)
    //                 └ 한 줄 받으면 → 모두에게 보내기 (BroadcastAsync)
    //
    //   ★ async/await: "기다리는 동안 스레드를 붙잡고 있지 않음".
    //     그래서 10명이 접속해도 스레드 10개가 필요 없고, 화면도 멈추지 않는다.
    //   ★ ConfigureAwait(false): 기다린 뒤 이어지는 코드는 아무 스레드(스레드 풀)에서 실행해도 된다는 뜻.
    //     이 클래스는 화면을 모르니까 화면 스레드로 돌아갈 필요가 없음.
    //     → 그래서 Log, UsersChanged 이벤트도 화면 스레드가 아닌 곳에서 옴. 받는 폼이 BeginInvoke로 넘겨야 함.
    public sealed class ChatServer : IDisposable
    {
        // 접속한 사람 한 명
        sealed class Connection(TcpClient tcp)
        {
            public TcpClient Tcp { get; } = tcp;
            public StreamWriter Writer { get; } = new(tcp.GetStream(), new UTF8Encoding(false)) { AutoFlush = true };
            public SemaphoreSlim WriteLock { get; } = new(1, 1);   // 두 곳에서 동시에 쓰면 글자가 섞이니까 한 번에 하나씩
            public string Name { get; set; } = "";
        }

        readonly List<Connection> _connections = [];
        readonly object _gate = new();   // _connections는 여러 스레드가 만지니까 lock으로 한 번에 하나만
        TcpListener? _listener;
        CancellationTokenSource? _cts;

        public bool IsRunning => _listener is not null;
        public int Port { get; private set; }

        // ※ 아래 두 이벤트는 화면 스레드가 아닌 곳에서 올 수 있음
        public event Action<string>? Log;
        public event Action<string[]>? UsersChanged;

        public void Start(int port)
        {
            if (IsRunning) return;
            var listener = new TcpListener(IPAddress.Loopback, port);   // 127.0.0.1 = 내 컴퓨터에서만 접속 가능
            listener.Start();                                          // 포트를 이미 누가 쓰고 있으면 SocketException
            _listener = listener;
            Port = ((IPEndPoint)listener.LocalEndpoint).Port;
            _cts = new CancellationTokenSource();
            _ = AcceptLoopAsync(listener, _cts.Token);                 // 기다리지 않고 돌려 둠 ("_ =" = 결과는 안 받음)
            Log?.Invoke($"서버 시작 — 127.0.0.1:{Port}");
        }

        public void Stop()
        {
            if (!IsRunning) return;
            _cts!.Cancel();
            _listener!.Stop();
            _listener = null;

            Connection[] all;
            lock (_gate) { all = [.. _connections]; _connections.Clear(); }
            foreach (var c in all) c.Tcp.Close();   // 끊으면 대화 창의 읽기 반복이 끝나면서 "연결이 끊겼어요"

            Log?.Invoke("서버 멈춤");
            UsersChanged?.Invoke([]);
        }

        public void Dispose() => Stop();

        public string[] UserNames
        {
            get { lock (_gate) return [.. _connections.Select(c => c.Name).Order()]; }
        }

        async Task AcceptLoopAsync(TcpListener listener, CancellationToken ct)
        {
            try
            {
                while (true)
                {
                    TcpClient tcp = await listener.AcceptTcpClientAsync(ct).ConfigureAwait(false);   // 누가 접속할 때까지 기다림
                    _ = HandleClientAsync(new Connection(tcp), ct);
                }
            }
            catch (Exception ex) when (ex is OperationCanceledException or ObjectDisposedException or SocketException)
            {
                // Stop()을 부르면 여기로 옴 = 정상 종료
            }
        }

        async Task HandleClientAsync(Connection c, CancellationToken ct)
        {
            bool joined = false;
            try
            {
                using var reader = new StreamReader(c.Tcp.GetStream(), Encoding.UTF8);

                // 1) 첫 줄은 반드시 join (이름)
                ChatPacket? first = ChatProtocol.FromLine(await reader.ReadLineAsync(ct).ConfigureAwait(false) ?? "");
                string name = first?.From.Trim() ?? "";
                string? error = first?.Type != ChatProtocol.Join ? "잘못된 접속이에요." : ChatProtocol.ValidateName(name);
                lock (_gate)
                {
                    // 이름 검사와 목록 추가를 한 lock 안에서 (둘 사이에 같은 이름이 끼어들지 못하게)
                    if (error is null && _connections.Any(o => o.Name == name)) error = $"'{name}' 이름은 이미 접속해 있어요.";
                    if (error is null) { c.Name = name; _connections.Add(c); joined = true; }
                }
                if (error is not null)
                {
                    await SendAsync(c, new ChatPacket(ChatProtocol.Error, Text: error)).ConfigureAwait(false);
                    return;   // finally에서 연결 끊음
                }

                Log?.Invoke($"→ {name} 들어옴");
                await BroadcastAsync(new ChatPacket(ChatProtocol.Notice, Text: $"{name} 님이 들어왔어요.", At: DateTime.Now)).ConfigureAwait(false);
                await BroadcastUsersAsync().ConfigureAwait(false);

                // 2) 그다음부터는 한 줄씩 받아서 모두에게
                while (await reader.ReadLineAsync(ct).ConfigureAwait(false) is { } line)   // null = 상대가 연결을 끊음
                {
                    ChatPacket? p = ChatProtocol.FromLine(line);
                    if (p?.Type != ChatProtocol.Message || string.IsNullOrWhiteSpace(p.Text)) continue;

                    string text = p.Text.Length > ChatProtocol.MaxMessageLength ? p.Text[..ChatProtocol.MaxMessageLength] : p.Text;
                    Log?.Invoke($"{name}: {text.ReplaceLineEndings(" ")}");
                    await BroadcastAsync(new ChatPacket(ChatProtocol.Message, name, text, DateTime.Now)).ConfigureAwait(false);
                }
            }
            catch (Exception ex) when (ex is IOException or OperationCanceledException or ObjectDisposedException or SocketException)
            {
                // 상대 창이 갑자기 닫힘, 서버 멈춤 등 → 아래 finally에서 정리
            }
            finally
            {
                bool removed;
                lock (_gate) removed = _connections.Remove(c);   // Stop()이 이미 비웠으면 false
                c.Tcp.Close();
                if (joined && removed)
                {
                    Log?.Invoke($"← {c.Name} 나감");
                    await BroadcastAsync(new ChatPacket(ChatProtocol.Notice, Text: $"{c.Name} 님이 나갔어요.", At: DateTime.Now)).ConfigureAwait(false);
                    await BroadcastUsersAsync().ConfigureAwait(false);
                }
            }
        }

        async Task BroadcastUsersAsync()
        {
            string[] names = UserNames;
            UsersChanged?.Invoke(names);
            await BroadcastAsync(new ChatPacket(ChatProtocol.UserList, Users: names)).ConfigureAwait(false);
        }

        async Task BroadcastAsync(ChatPacket packet)
        {
            Connection[] targets;
            lock (_gate) targets = [.. _connections];   // 복사본으로 돌림 (보내는 동안 누가 나가도 괜찮게)
            foreach (var c in targets)
                await SendAsync(c, packet).ConfigureAwait(false);
        }

        static async Task SendAsync(Connection c, ChatPacket packet)
        {
            await c.WriteLock.WaitAsync().ConfigureAwait(false);
            try
            {
                await c.Writer.WriteLineAsync(ChatProtocol.ToLine(packet)).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException or InvalidOperationException)
            {
                c.Tcp.Close();   // 못 보내면 끊어 버림 → 그 사람의 읽기 반복이 끝나면서 정리됨
            }
            finally
            {
                c.WriteLock.Release();
            }
        }
    }
}
