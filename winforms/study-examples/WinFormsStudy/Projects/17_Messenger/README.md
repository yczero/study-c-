# 17 사내 메신저 (미니 프로젝트)

[← 예제 모음으로](../../../README.md)

서버 창 하나와 대화 창 여러 개로 **내 컴퓨터 안에서(127.0.0.1)** 채팅을 해요. 메뉴에서 서버 창을 열고 [▶ 시작] → [💬 대화 창 열기]를 두세 번 누르면, 창마다 다른 사람이 되어 이야기를 주고받을 수 있어요.

이번 주제는 **"기다리는 동안에도 화면이 멈추지 않는 프로그램"**이에요. 회사 프로그램에서 서버·장비·DB와 통신할 때 늘 만나는 문제예요.

**새로 나오는 것**
- **`async` / `await`**: 접속·받기·보내기를 기다리는 동안 화면이 멈추지 않게
- **`TcpListener` / `TcpClient`**: 서버가 접속을 기다리고, 클라이언트가 접속하기
- **다른 스레드에서 온 일을 화면 스레드로 넘기기**: `InvokeRequired` + `BeginInvoke`
- **통신 코드와 화면 코드 나누기**: 통신 클래스는 화면을 모르고, 받은 것을 **이벤트**로 알리기만 해요
- **ListBox 직접 그리기** (`DrawMode = OwnerDrawVariable`): 말풍선, 줄마다 다른 높이
- **한 줄 = JSON 하나**로 주고받는 간단한 약속(프로토콜)

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [ChatProtocol.cs](ChatProtocol.cs) | 주고받는 편지 모양(`ChatPacket`)과 종류 5개, JSON 한 줄로 바꾸기, 이름 검사 |
| [ChatServer.cs](ChatServer.cs) | **서버** (접속 받기, 사람마다 읽기 반복, 모두에게 보내기). 화면 코드 없음 |
| [ChatClient.cs](ChatClient.cs) | **클라이언트** (접속, 보내기, 받기 반복 → 이벤트). 화면 코드 없음 |
| [ChatServerForm.cs](ChatServerForm.cs) | 서버 창 (시작·멈춤, 접속자, 로그, 대화 창 열기) |
| [ChatClientForm.cs](ChatClientForm.cs) | 대화 창 (접속·끊기, **말풍선 그리기**, 보내기) |

- 저장하는 파일은 없어요. 서버를 멈추면 대화도 사라져요.
- 다른 PC에서는 접속이 안 돼요. 서버가 `IPAddress.Loopback`(127.0.0.1)에서만 기다려요. ([ChatServer.cs:44](ChatServer.cs#L44))

## 서버 창

![서버 창](../../../images/17-server.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `nudPort` | NumericUpDown | 포트 번호 (기본 5050). 실행 중에는 꺼짐 | [ChatServerForm.cs:23](ChatServerForm.cs#L23) |
| 2 | `btnStart` | Button | 서버 시작. 포트를 다른 프로그램이 쓰고 있으면 알림 | [ChatServerForm.cs:52](ChatServerForm.cs#L52) |
| 3 | `btnStop` | Button | 서버 멈춤. 접속한 사람은 모두 끊김 | [ChatServerForm.cs:65](ChatServerForm.cs#L65) |
| 4 | `lblState` | Label | 실행 중(초록) / 멈춤(회색) | [ChatServerForm.cs:71](ChatServerForm.cs#L71) |
| 5 | `lstUsers` | ListBox | 지금 접속한 사람 | [ChatServerForm.cs:45](ChatServerForm.cs#L45) |
| 6 | `txtLog` | TextBox | 서버에서 일어난 일 (들어옴, 나감, 받은 말) | [ChatServerForm.cs:42](ChatServerForm.cs#L42) |
| 7 | `btnOpenChat` | Button | 대화 창 열기. 이름이 민수 → 지영 → 현우…로 바뀌어 들어가요 | [ChatServerForm.cs:80](ChatServerForm.cs#L80) |

5번과 6번은 **서버의 이벤트**로 바뀌어요. 그런데 이 이벤트는 화면 스레드가 아닌 곳에서 와요. 그래서 바로 컨트롤을 만지지 않고 `OnUi`로 넘겨요. ([ChatServerForm.cs:31](ChatServerForm.cs#L31))

## 대화 창

![대화 창 — 민수](../../../images/17-chat.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `txtName` | TextBox | 내 이름 (10자까지). Enter = 접속 | [ChatClientForm.cs:86](ChatClientForm.cs#L86) |
| 2 | `btnConnect` | Button | 접속 (`async void` + `await`) | [ChatClientForm.cs:51](ChatClientForm.cs#L51) |
| 3 | `btnDisconnect` | Button | 끊기 | [ChatClientForm.cs:83](ChatClientForm.cs#L83) |
| 4 | `lblState` | Label | 접속됨(초록) / 연결 안 됨(회색) | [ChatClientForm.cs:95](ChatClientForm.cs#L95) |
| 5 | `lstChat` | **ListBox (직접 그림)** | 대화. 내 말 = 오른쪽 파랑, 남의 말 = 왼쪽 흰색 + 이름, 알림 = 가운데 회색 | [ChatClientForm.cs:186](ChatClientForm.cs#L186) |
| 6 | `lstUsers` | ListBox | 접속자. 내 이름 옆에 "(나)" | [ChatClientForm.cs:119](ChatClientForm.cs#L119) |
| 7 | `txtMessage` | TextBox | 보낼 말 (500자까지) | — |
| 8 | `btnSend` | Button | 보내기. 폼의 `AcceptButton`이라 **Enter**로도 보내져요 | [ChatClientForm.cs:138](ChatClientForm.cs#L138) |

### 같은 대화, 다른 창

| 지영의 창 (민수 말이 왼쪽) | 서버를 멈춘 뒤 민수의 창 |
| --- | --- |
| ![대화 창 — 지영](../../../images/17-chat-other.png) | ![연결이 끊긴 대화 창](../../../images/17-chat-offline.png) |

같은 편지를 받아도 **보낸 사람(`From`)이 나인지**에 따라 그리는 위치와 색이 달라요. ([ChatClientForm.cs:181](ChatClientForm.cs#L181))

서버가 멈추면 받기 반복이 끝나면서 `Disconnected` 이벤트가 오고, 빨간 알림을 남긴 뒤 [접속]이 다시 켜져요. ([ChatClientForm.cs:129](ChatClientForm.cs#L129))

## 기능 흐름 따라가기

**전체 모양**

```
 대화 창 (민수)          서버                    대화 창 (지영)
 ChatClientForm         ChatServer              ChatClientForm
   └ ChatClient ──────▶ 사람마다 읽기 반복 ──────▶ ChatClient
                        받은 말을 모두에게 보냄
     ◀───────────────── (보낸 민수 자신에게도) 
```

주고받는 것은 **한 줄 = JSON 하나**예요. 종류(`Type`)는 5개예요. ([ChatProtocol.cs:18](ChatProtocol.cs#L18))

```
{"Type":"join","From":"민수",...}                    접속하면서 내 이름 알리기 (클라이언트 → 서버)
{"Type":"msg","From":"민수","Text":"안녕",...}         말 (양쪽)
{"Type":"sys","Text":"지영 님이 들어왔어요.",...}      알림 (서버 → 모두)
{"Type":"users","Users":["민수","지영"],...}         접속자 목록 (서버 → 모두)
{"Type":"error","Text":"'민수' 이름은 이미 …",...}    거절 이유. 보내고 바로 끊음
```

말 안에 줄바꿈이 있어도 JSON에서는 `\n` 글자로 바뀌어서 한 줄이 유지돼요.

**1. 서버 시작**

1. `TcpListener`를 127.0.0.1의 포트에 열어요. ([ChatServer.cs:44](ChatServer.cs#L44))
2. `_ = AcceptLoopAsync(...)`: 접속 기다리기를 **기다리지 않고** 돌려 둬요. `Start`는 바로 끝나서 화면이 멈추지 않아요. ([ChatServer.cs:49](ChatServer.cs#L49))
3. `await listener.AcceptTcpClientAsync()`: 누가 접속할 때까지 기다려요. 접속하면 그 사람 몫의 `HandleClientAsync`를 또 돌려 두고, 다시 기다려요. ([ChatServer.cs:81](ChatServer.cs#L81))

**2. 접속하기** ([접속] 클릭)

1. `btnConnect_Click`은 `async void`예요. 버튼 이벤트처럼 "누가 기다려 주지 않는" 곳에서만 `async void`를 써요. ([ChatClientForm.cs:51](ChatClientForm.cs#L51))
2. `await client.ConnectAsync(...)`: 접속하는 동안 이 메서드는 잠깐 빠져나가고, 창은 계속 그려지고 눌려요. 접속이 끝나면 **화면 스레드로 돌아와서** 다음 줄(`SetConnected(true)`)부터 이어서 실행돼요. ([ChatClientForm.cs:70](ChatClientForm.cs#L70))
3. 클라이언트는 첫 줄로 `join`을 보내고, 받기 반복을 돌려 둬요. ([ChatClient.cs:36](ChatClient.cs#L36))
4. 서버는 첫 줄을 읽고 이름을 검사해요. 같은 이름이 있으면 `error`를 보내고 끊어요. ([ChatServer.cs:105](ChatServer.cs#L105))
5. 통과하면 모두에게 "들어왔어요" 알림과 접속자 목록을 보내요.

**3. 말 보내기 → 모두가 받기**

1. `btnSend_Click` → `await _client.SendAsync(text)` ([ChatClientForm.cs:138](ChatClientForm.cs#L138))
2. 서버의 읽기 반복이 한 줄을 받아요. 500자보다 길면 잘라요. ([ChatServer.cs:124](ChatServer.cs#L124))
3. `BroadcastAsync`: 보낸 사람을 포함해 **모두에게** 보내요. 보낸 시각은 서버 시계로 붙여요. ([ChatServer.cs:154](ChatServer.cs#L154))
4. 각 클라이언트의 받기 반복이 받아서 `PacketReceived` 이벤트를 보내요. ([ChatClient.cs:45](ChatClient.cs#L45))
5. 대화 창의 `Client_PacketReceived`가 `OnUi`로 화면 스레드에 넘겨서 `lstChat`에 넣어요. ([ChatClientForm.cs:111](ChatClientForm.cs#L111))

그래서 내가 보낸 말도 화면에 바로 넣지 않아요. 서버를 한 바퀴 돌아서 돌아왔을 때 넣어요. 그래야 모든 창의 순서가 같아요.

**★ 화면 스레드로 넘기기** ([ChatClientForm.cs:38](ChatClientForm.cs#L38))

```cs
void OnUi(Action action)
{
    if (InvokeRequired) BeginInvoke(action);   // 다른 스레드면 → 화면 스레드에 줄 세우고 바로 돌아옴
    else action();                             // 이미 화면 스레드면 → 그냥 실행
}
```

- WinForms 컨트롤은 **만든 스레드(화면 스레드)에서만** 만질 수 있어요.
- 받기 반복은 `await ... ConfigureAwait(false)` 뒤라서 스레드 풀에서 돌아요. 여기서 바로 `lstChat.Items.Add`를 부르면 "크로스 스레드 작업이 잘못되었습니다" 예외가 나요.
- `Invoke`(기다림) 대신 `BeginInvoke`(안 기다림)를 써요. 창이 닫히는 중에 `Invoke`로 기다리면 서로 기다리다 멈출 수 있어요.

**말풍선 그리기** ([ChatClientForm.cs:171](ChatClientForm.cs#L171))

1. `MeasureItem`: 항목을 넣을 때 한 번 불려요. 글자를 말풍선 최대 너비(목록의 62%)로 줄바꿈해서 높이를 재요.
2. `DrawItem`: 그 칸을 그릴 때마다 불려요. 배경 → 이름 → 둥근 사각형(`GraphicsPath`) → 글자 → 시각 순서로 그려요. ([ChatClientForm.cs:228](ChatClientForm.cs#L228))
3. 창 너비가 바뀌면 줄바꿈이 달라지니까, 항목을 다시 넣어서 높이를 다시 재요. ([ChatClientForm.cs:253](ChatClientForm.cs#L253))

> 만들면서 겪은 것: 처음에는 `Resize` 이벤트 안에서 바로 항목을 지우고 다시 넣었어요. 그랬더니 **대화 창이 뜨다가 그대로 멈췄어요.** ListBox가 처음 만들어지는 중에도 `Resize`가 오는데, 그 도중에 항목을 건드려서 목록이 꼬인 거예요. `BeginInvoke`로 "지금 하던 일이 끝난 뒤에" 하도록 미뤘더니 해결됐어요. ([ChatClientForm.cs:246](ChatClientForm.cs#L246))

**여러 곳에서 동시에 쓰기 막기** ([ChatServer.cs:25](ChatServer.cs#L25))

- 서버는 여러 사람의 말을 동시에 처리해요. 그래서 한 사람에게 두 줄을 동시에 쓰면 글자가 섞일 수 있어요.
- `SemaphoreSlim(1, 1)`로 한 번에 하나씩만 쓰게 막아요. `lock`과 비슷한데, 안에서 `await`를 쓸 수 있어요.
- 접속자 목록은 `lock (_gate)`로 지켜요. 돌면서 보낼 때는 **복사본**으로 돌려요. 보내는 동안 누가 나가도 괜찮아요. ([ChatServer.cs:157](ChatServer.cs#L157))

## 직접 해 보기

- 귓속말: `/w 지영 안녕`으로 보내면 지영에게만 가게 하기 (`ChatPacket`에 `To` 추가 → 서버 `BroadcastAsync` 대신 한 명에게만 `SendAsync`)
- 대화 창을 닫았다 열어도 전에 한 대화가 보이게, 서버가 최근 말 20개를 기억해 뒀다가 새로 들어온 사람에게 보내기
- "지영 님이 입력 중…" 표시 (`typing` 종류를 하나 더 만들고, `txtMessage.TextChanged`에서 보내기)
- 내 이름이 들어간 말을 받으면 창 제목을 깜빡이거나 `SystemSounds.Beep.Play()`
- `127.0.0.1` 대신 `IPAddress.Any`로 바꿔서 같은 사무실 다른 PC에서 접속해 보기 (방화벽 허용 필요, 회사 보안 규칙 먼저 확인)
