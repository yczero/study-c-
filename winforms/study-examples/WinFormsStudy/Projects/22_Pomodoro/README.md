# 22 뽀모도로 타이머 (미니 프로젝트)

[← 예제 모음으로](../../../README.md)

**25분 집중 → 5분 휴식**을 되풀이하고, 집중을 4번 하면 15분 길게 쉬는 공부 타이머예요. 남은 시간은 원형 링으로 보이고, 최소화하면 트레이에 남은 분이 숫자로 떠요. 끝나면 소리와 알림으로 알려 주고, 끝낸 집중은 기록으로 남아 오늘 합계와 최근 7일 막대 차트로 보여요.

**새로 나오는 것**
- **Control을 물려받아 직접 그리는 컨트롤 두 개**: 원형 진행 링(`RingView`), 막대 차트(`WeekChartView`). `OnPaint`로 그리고, 속성을 바꾸면 `Invalidate()`
- **정확한 타이머**: 틱마다 1초씩 빼지 않고 "끝나는 시각 − 지금"으로 남은 시간 계산
- **상태 기계**: 집중 → 짧은 휴식 → … → 긴 휴식 → 집중. 규칙을 화면 없는 클래스(`PomodoroEngine`)에 모으기
- **숫자를 그린 트레이 아이콘**: Bitmap에 그려서 `GetHicon()`으로 아이콘 만들기, 윈도우 API(`DestroyIcon`)를 `DllImport`로 불러서 정리하기
- **알림 소리**(`SystemSounds`), **항상 위**(`TopMost`), **작업 표시줄 제목에 남은 시간**
- **ListView 자세히 보기**(열 머리글, 격자, 한 줄 전체 선택), Delete로 기록 지우기
- 설정 창에서 **복사본을 고치고 저장할 때만 바꾸기**(`MemberwiseClone`), `NumericUpDown`
- 트레이 · 풍선 알림의 기본은 14번 일정 관리에서 나왔어요. 여기서는 아이콘을 직접 만드는 게 새로워요.

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [PomodoroForm.cs](PomodoroForm.cs) | 메인 화면 (시간 흐름, 버튼, 트레이, 기록, 단축키) |
| [PomodoroForm.Designer.cs](PomodoroForm.Designer.cs) | 배치, 트레이 아이콘과 메뉴, 타이머 |
| [RingView.cs](RingView.cs) | 원형 진행 링 (직접 그리는 Control) |
| [WeekChartView.cs](WeekChartView.cs) | 최근 7일 막대 차트 (직접 그리는 Control) |
| [PomodoroSettingsDialog.cs](PomodoroSettingsDialog.cs) | 설정 창 |
| [PomodoroSettingsDialog.Designer.cs](PomodoroSettingsDialog.Designer.cs) | 설정 창 배치 |
| [PomodoroModels.cs](PomodoroModels.cs) | 설정, 타이머 규칙(`PomodoroEngine`), 기록, 저장 (화면 코드 없음) |

- 저장 위치: `%AppData%\WinFormsStudy\pomodoro.json` (설정 + 기록)
- 단축키: **스페이스** = 시작 / 일시정지

## 메인 화면 (집중하는 중)

![뽀모도로 메인 화면](../../../images/22-pomodoro.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `btnSettings` | ToolStripButton | 설정 창 | [PomodoroForm.cs:246](PomodoroForm.cs#L246) |
| 2 | `btnTopMost` | ToolStripButton (`CheckOnClick`) | 눌려 있으면 다른 창보다 늘 위에 (`TopMost = true`) | [PomodoroForm.cs:259](PomodoroForm.cs#L259) |
| 3 | `lblMode` | Label | 지금 모드. 집중 빨강 · 짧은 휴식 초록 · 긴 휴식 파랑 | [PomodoroForm.cs:116](PomodoroForm.cs#L116) |
| 4 | `ringView` | RingView (직접 만든 Control) | 지나간 만큼 색칠한 링 + 남은 시간 | [RingView.cs:53](RingView.cs#L53) |
| 5 | `btnStart` | Button (`FlatStyle.Flat`) | 시작 · 일시정지 · 계속. 색은 모드 따라 | [PomodoroForm.cs:213](PomodoroForm.cs#L213) |
| 6 | `btnReset` | Button | 지금 것을 처음부터 | [PomodoroForm.cs:231](PomodoroForm.cs#L231) |
| 7 | `btnSkip` | Button | 다음 모드로. 기록에는 안 남아요 | [PomodoroForm.cs:238](PomodoroForm.cs#L238) |
| 8 | `txtTask` | TextBox | 지금 하는 일. 집중이 끝나면 이 글자로 기록 | [PomodoroForm.cs:84](PomodoroForm.cs#L84) |
| 9 | `lblCycle` | Label | 이번 묶음에서 끝낸 집중 ●, 남은 것 ○ | [PomodoroForm.cs:124](PomodoroForm.cs#L124) |
| 10 | `lblNext` | Label | 끝나면 무엇이 오는지 | [PomodoroForm.cs:125](PomodoroForm.cs#L125) |
| 11 | `lblToday` | Label | 오늘 집중 합계와 횟수 | [PomodoroForm.cs:298](PomodoroForm.cs#L298) |
| 12 | `lvHistory` | ListView (`View.Details`) | 오늘 끝낸 집중. 최근 것이 위. 고르고 Delete로 지우기 | [PomodoroForm.cs:280](PomodoroForm.cs#L280) |
| 13 | `weekChart` | WeekChartView (직접 만든 Control) | 최근 7일. 오늘만 진한 색 | [WeekChartView.cs:27](WeekChartView.cs#L27) |
| 14 | `lblStatus` | ToolStripStatusLabel | 방금 일어난 일 | — |

> 그림은 실제 캡처가 아니라 같은 모양으로 다시 그린 것이에요. 실행해서 직접 캡처해 바꿔 넣어도 좋아요.

## 휴식 중에 일시정지

![짧은 휴식 일시정지](../../../images/22-pomodoro-break.png)

| 번호 | 무엇 | 설명 | 코드 |
| --- | --- | --- | --- |
| 1 | `lblMode` | 짧은 휴식 = 초록. 링 · 버튼 색도 같이 바뀌어요 | [PomodoroForm.cs:116](PomodoroForm.cs#L116) |
| 2 | 링 작은 글자 | 멈춰 있으면 "일시정지", 한 번도 안 눌렀으면 "시작을 눌러요" | [PomodoroForm.cs:104](PomodoroForm.cs#L104) |
| 3 | `btnStart` | 멈춘 뒤에는 "▶ 계속" | [PomodoroForm.cs:118](PomodoroForm.cs#L118) |
| 4 | `lblCycle` | 집중 3번 끝 → ●●●○ | [PomodoroForm.cs:124](PomodoroForm.cs#L124) |
| 5 | `lblToday` | 60분이 넘으면 "1시간 15분" | [PomodoroModels.cs:177](PomodoroModels.cs#L177) |

## 트레이 아이콘과 알림

![트레이 아이콘, 우클릭 메뉴, 알림](../../../images/22-tray.png)

| 번호 | 이름 | 설명 | 코드 |
| --- | --- | --- | --- |
| 1 | `notifyIcon1` | 남은 분(15)을 그린 아이콘. 1분마다 새로 만들어요. 멈추면 회색. 마우스를 올리면 "집중 14:32 남음" | [PomodoroForm.cs:137](PomodoroForm.cs#L137) |
| 2 | `cmsTray` | 우클릭 메뉴: 시작/일시정지 · 창 열기 · 끝내기. 아이콘을 두 번 눌러도 창이 열려요 | [PomodoroForm.Designer.cs:305](PomodoroForm.Designer.cs#L305) |
| 3 | 풍선 알림 | 끝날 때 `ShowBalloonTip`. 윈도우 11에서는 오른쪽 아래 알림으로 보여요 | [PomodoroForm.cs:98](PomodoroForm.cs#L98) |

**아이콘을 코드로 그리기** ([PomodoroForm.cs:159](PomodoroForm.cs#L159))

1. 32×32 `Bitmap`에 색 동그라미와 숫자를 그려요.
2. `bitmap.GetHicon()`으로 윈도우 아이콘 핸들을 받아요.
3. `Icon.FromHandle(handle)`로 감싸고 `Clone()`으로 복사본을 만들어요. 복사본은 자기 핸들을 따로 가져요.
4. 원래 핸들은 `DestroyIcon`으로 지워요. ([PomodoroForm.cs:156](PomodoroForm.cs#L156))

`GetHicon`이 만든 핸들은 .NET이 정리해 주지 않아요. 지우지 않으면 1분마다 하나씩 쌓여서, 오래 켜 두면 윈도우의 아이콘 자원이 바닥나요. 그래서 .NET에 없는 윈도우 함수 `DestroyIcon`을 `[DllImport("user32.dll")]`로 직접 불러요. 아이콘은 상태(모드 / 남은 분 / 돌아가는지)가 바뀔 때만 다시 만들고, 전 아이콘은 `Dispose()`해요.

> 알아 두기: 창을 닫을 때 `notifyIcon1.Visible = false`를 안 하면, 프로그램이 끝나도 트레이에 아이콘이 남아 있다가 마우스를 올려야 사라져요. ([PomodoroForm.cs:326](PomodoroForm.cs#L326))

## 설정 창

![설정 창](../../../images/22-settings.png)

| 번호 | 이름 | 종류 | 하는 일 |
| --- | --- | --- | --- |
| 1 ~ 4 | `nudFocus`, `nudShort`, `nudLong`, `nudEvery` | NumericUpDown | 집중 1~90분, 짧은 휴식 1~30분, 긴 휴식 1~60분, 긴 휴식 간격 2~8번. `Minimum` · `Maximum` 밖의 값은 아예 못 넣어요 |
| 5 | `chkAutoStart` | CheckBox | 끝나면 다음 것을 바로 시작 |
| 6 | `chkSound` | CheckBox | 끝날 때 윈도우 알림 소리 |
| 7 | `chkTray` | CheckBox | 최소화하면 작업 표시줄 대신 트레이로 |
| 8 | `btnDefault` | Button | 25 / 5 / 15 / 4로 되돌리기 ([PomodoroSettingsDialog.cs:23](PomodoroSettingsDialog.cs#L23)) |
| 9 | `btnOk` | Button (`DialogResult = OK`) | 복사본에 값을 넣고 창 닫기 ([PomodoroSettingsDialog.cs:33](PomodoroSettingsDialog.cs#L33)) |

창을 열 때 설정을 **복사**해서(`Copy()` = `MemberwiseClone`) 그 복사본만 고쳐요. 취소하면 복사본을 버리니까 원래 설정은 그대로예요. 집중하는 중에 시간을 바꾸면 지금 것은 그대로 가고, 다음 것부터 새 시간이 돼요. ([PomodoroModels.cs:112](PomodoroModels.cs#L112))

## 기능 흐름 따라가기

**남은 시간 계산: 끝나는 시각 − 지금** ([PomodoroModels.cs:64](PomodoroModels.cs#L64))

```
시작        → _endsAt = 지금 + 남은 시간
돌아가는 중 → 남은 시간 = _endsAt - 지금
일시정지    → _remaining = 그때 남은 시간 (멈춰 있는 동안은 안 줄어듦)
다시 시작   → _endsAt = 지금 + _remaining
```

`Timer`는 정확한 시계가 아니에요. 창을 끌거나 컴퓨터가 바쁘면 틱이 늦게 와요. 틱마다 "1초 빼기"를 하면 늦은 만큼 시간이 점점 밀려요. 끝나는 시각을 기억해 두고 매번 `지금`과 비교하면, 틱이 늦게 와도 화면에 보이는 숫자는 늘 맞아요. 그래서 타이머 간격도 1초가 아니라 0.25초로 자주 확인해요. ([PomodoroForm.Designer.cs:345](PomodoroForm.Designer.cs#L345))

**시간이 다 되면** ([PomodoroForm.cs:76](PomodoroForm.cs#L76))

1. `_engine.Tick(now)`: 끝났으면 다음 모드로 넘기고, 막 끝난 것(모드, 시작 시각)을 돌려줘요. ([PomodoroModels.cs:103](PomodoroModels.cs#L103))
2. 집중이 끝났으면 기록에 넣고 저장 → 오늘 목록과 차트를 새로 ([PomodoroForm.cs:84](PomodoroForm.cs#L84))
3. 소리 (`SystemSounds.Asterisk.Play()`) → 트레이 풍선 알림 ([PomodoroForm.cs:94](PomodoroForm.cs#L94))
4. "끝나면 다음 것 바로 시작"이 켜져 있으면 다음 것을 시작

**모드 넘기기** ([PomodoroModels.cs:120](PomodoroModels.cs#L120))

```
집중이 끝남 → 이번 묶음 +1 → 4번 채웠으면 긴 휴식, 아니면 짧은 휴식
휴식이 끝남 → 집중 (긴 휴식이 끝났으면 묶음을 0부터)
건너뛰기   → 똑같이 넘기지만 묶음 수는 안 늘어남
```

`PomodoroEngine`은 시계를 직접 읽지 않고 `now`를 받아요. 그래서 "25분 뒤"를 기다리지 않고도 `Tick(시작 + 25분)`처럼 불러서 규칙을 확인해 볼 수 있어요.

**원형 링 그리기** ([RingView.cs:53](RingView.cs#L53))

- `SetStyle(... OptimizedDoubleBuffer ...)`: 화면 밖 그림에 다 그린 다음 한 번에 보여 줘요. 0.25초마다 다시 그려도 깜빡이지 않아요. ([RingView.cs:20](RingView.cs#L20))
- 회색 원을 먼저 그리고, `DrawArc(펜, 사각형, -90, 360 × 진행)`으로 색 호를 그려요. 각도 0도는 3시 방향이라서 12시에서 시작하려면 -90도부터. ([RingView.cs:73](RingView.cs#L73))
- 펜이 굵으면 선의 절반은 사각형 바깥으로 나가서, 굵기만큼 안쪽으로 줄여서 그려요.
- 글꼴 크기를 링 크기에 맞춰 계산해서, 컨트롤 크기를 바꿔도 비율이 그대로예요.

## 직접 해 보기

- 집중 중에 남은 시간이 1분이면 링을 깜빡이게 하기
- 기록을 CSV로 내보내기 (`SaveFileDialog` + `string.Join(",", ...)`)
- 할 일별 합계 보기 (`GroupBy(s => s.Task)`로 "C# LINQ 복습 — 50분")
- 작업 표시줄 버튼에 진행 막대 보이기 (윈도우 `ITaskbarList3` — 조금 어려운 도전)
- 미니 모드: 작은 창에 링만 보이게 (`FormBorderStyle.None`, 마우스로 창 끌기)
- 하루 목표(예: 2시간)를 정하고 차트에 목표선 그리기
