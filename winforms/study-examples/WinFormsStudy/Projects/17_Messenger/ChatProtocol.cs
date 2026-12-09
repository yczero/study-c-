using System.Text.Encodings.Web;
using System.Text.Json;

namespace WinFormsStudy.Projects
{
    // 서버와 대화 창이 주고받는 "편지 한 통".
    //   Type이 무엇이냐에 따라 쓰는 칸이 다름:
    //     join  (창 → 서버)  From = 내 이름              "들어갈게요"
    //     msg   (창 → 서버)  Text = 할 말
    //     msg   (서버 → 창)  From, Text, At              "누가 몇 시에 뭐라고 했어요"
    //     sys   (서버 → 창)  Text, At                    "민수 님이 들어왔어요"
    //     users (서버 → 창)  Users = 접속자 이름들
    //     error (서버 → 창)  Text = 거절 이유 (같은 이름이 이미 있음 등) → 서버가 연결을 끊음
    public record ChatPacket(string Type, string From = "", string Text = "", DateTime At = default, string[]? Users = null);

    public static class ChatProtocol
    {
        public const string Join = "join", Message = "msg", Notice = "sys", UserList = "users", Error = "error";
        public const int DefaultPort = 5050;
        public const int MaxNameLength = 10;
        public const int MaxMessageLength = 500;

        // 들여쓰기 없이 한 줄로 → "한 줄 = 편지 한 통"
        // (할 말에 줄바꿈이 있어도 JSON이 \n으로 바꿔 적어서 한 줄이 유지됨)
        static readonly JsonSerializerOptions Options = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

        public static string ToLine(ChatPacket packet) => JsonSerializer.Serialize(packet, Options);

        // 이상한 줄이 오면 null (프로그램이 죽지 않게)
        public static ChatPacket? FromLine(string line)
        {
            try { return JsonSerializer.Deserialize<ChatPacket>(line, Options); }
            catch (JsonException) { return null; }
        }

        public static string? ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "이름을 입력하세요.";
            if (name.Trim().Length > MaxNameLength) return $"이름은 {MaxNameLength}글자까지예요.";
            return null;
        }
    }
}
