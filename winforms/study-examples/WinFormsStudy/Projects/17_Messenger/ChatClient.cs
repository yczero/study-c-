using System.Net.Sockets;
using System.Text;

namespace WinFormsStudy.Projects
{
    // 대화 창 쪽 통신 (화면 코드 없음).
    //
    //   ConnectAsync → 서버에 접속 + join 보내기 + 받기 반복 시작 (ReceiveLoopAsync)
    //   SendAsync    → 한 줄 보내기
    //   받은 편지는 PacketReceived 이벤트, 끊기면 Disconnected 이벤트로 알림.
    //
    //   ★ 두 이벤트는 "받기 반복"이 돌고 있는 스레드(스레드 풀)에서 옴 = 화면 스레드가 아님!
    //     폼이 이 이벤트 안에서 컨트롤을 바로 만지면
    //     "크로스 스레드 작업이 잘못되었습니다" 예외가 남 → ChatClientForm.OnUi를 보세요.
    public sealed class ChatClient : IDisposable
    {
        TcpClient? _tcp;
        StreamWriter? _writer;
        string _closeReason = "서버와 연결이 끊겼어요.";

        public string Name { get; private set; } = "";

        public event Action<ChatPacket>? PacketReceived;
        public event Action<string>? Disconnected;   // 끊긴 이유

        public async Task ConnectAsync(string host, int port, string name)
        {
            var tcp = new TcpClient();
            await tcp.ConnectAsync(host, port).ConfigureAwait(false);   // 서버가 없으면 SocketException
            NetworkStream stream = tcp.GetStream();
            _tcp = tcp;
            _writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
            Name = name;

            await _writer.WriteLineAsync(ChatProtocol.ToLine(new ChatPacket(ChatProtocol.Join, name))).ConfigureAwait(false);
            _ = ReceiveLoopAsync(new StreamReader(stream, Encoding.UTF8));   // 기다리지 않고 돌려 둠
        }

        async Task ReceiveLoopAsync(StreamReader reader)
        {
            try
            {
                using (reader)
                {
                    while (await reader.ReadLineAsync().ConfigureAwait(false) is { } line)   // 서버가 끊으면 null
                    {
                        if (ChatProtocol.FromLine(line) is not { } packet) continue;
                        if (packet.Type == ChatProtocol.Error) _closeReason = packet.Text;
                        PacketReceived?.Invoke(packet);
                    }
                }
            }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException)
            {
                // 내가 Disconnect()로 끊었거나 서버가 사라짐
            }
            _tcp?.Close();
            Disconnected?.Invoke(_closeReason);
        }

        public async Task SendAsync(string text)
        {
            if (_writer is null) return;
            await _writer.WriteLineAsync(ChatProtocol.ToLine(new ChatPacket(ChatProtocol.Message, Name, text))).ConfigureAwait(false);
        }

        public void Disconnect()
        {
            _closeReason = "연결을 끊었어요.";
            _tcp?.Close();   // → 받기 반복이 끝나면서 Disconnected 이벤트
        }

        public void Dispose() => Disconnect();
    }
}
