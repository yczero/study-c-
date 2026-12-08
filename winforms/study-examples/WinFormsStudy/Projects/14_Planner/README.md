# 14 일정 관리 + 알림 (미니 프로젝트)

[← 예제 모음으로](../../../README.md)

달력에서 날짜를 고르고 일정을 추가하면, 시간이 됐을 때 작업 표시줄 오른쪽 아래에 알림 풍선이 떠요. 창을 최소화하면 트레이(알림 영역)로 숨어요.

**새로 나오는 것**: `MonthCalendar`(굵은 날짜), `CheckedListBox`(체크 = 완료), `NotifyIcon`(트레이 아이콘 + 풍선 알림), `ToolTip`(마우스를 올리면 뜨는 설명), 시간만 고르는 `DateTimePicker`, 날짜 + 시간 합치기

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [PlannerForm.cs](PlannerForm.cs) | 메인 화면의 이벤트 처리 (달력, 목록, 추가·수정·삭제, 알림, 트레이) |
| [PlannerForm.Designer.cs](PlannerForm.Designer.cs) | 컨트롤 배치 + 눈에 안 보이는 부품(NotifyIcon, Timer, ToolTip, 트레이 메뉴) |
| [ScheduleDialog.cs](ScheduleDialog.cs) | 일정 추가·수정 창 |
| [PlannerModels.cs](PlannerModels.cs) | 일정 데이터 + "지금 알릴 일정" 고르기 + 저장 |

저장 위치: `%AppData%\WinFormsStudy\planner.json` (빈 일정으로 시작)

## 메인 화면

![일정 관리 메인 화면](../../../images/14-planner.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `calMonth` | MonthCalendar | 날짜 고르기. 일정이 있는 날은 굵게 (`BoldedDates`) | [PlannerForm.cs:59](PlannerForm.cs#L59) |
| 2 | `lblMonthInfo` | Label | 이번 달 일정 수 / 남은 일 | [PlannerForm.cs:65](PlannerForm.cs#L65) |
| 3 | `btnToday` | Button | 달력을 오늘로 | [PlannerForm.cs:139](PlannerForm.cs#L139) |
| 4 | `chkTray` | CheckBox | 켜져 있으면 최소화할 때 트레이로 숨김 | [PlannerForm.cs:172](PlannerForm.cs#L172) |
| 5 | `lblDate` | Label | 고른 날짜 | [PlannerForm.cs:50](PlannerForm.cs#L50) |
| 6 | `clbSchedules` | CheckedListBox | 그날 일정. 체크하면 완료로 저장. 보이는 글자는 `Schedule.ToString()` | [PlannerForm.cs:85](PlannerForm.cs#L85) |
| 7 | `txtMemo` | TextBox | 고른 일정의 시간·알림·메모 (`ReadOnly`) | [PlannerForm.cs:71](PlannerForm.cs#L71) |
| 8 | `btnAdd` | Button | 일정 추가 (ScheduleDialog) | [PlannerForm.cs:96](PlannerForm.cs#L96) |
| 9 | `btnEdit` | Button | 수정 | [PlannerForm.cs:109](PlannerForm.cs#L109) |
| 10 | `btnDelete` | Button | 삭제 (확인 창) | [PlannerForm.cs:127](PlannerForm.cs#L127) |

**화면에 안 보이는 부품** (디자이너에서는 폼 아래 회색 칸에 있어요)

| 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- |
| `notifyIcon1` | NotifyIcon | 작업 표시줄 오른쪽 아래 아이콘 + 풍선 알림. 더블클릭하면 창 다시 열기 | [PlannerForm.cs:185](PlannerForm.cs#L185) |
| `cmsTray` | ContextMenuStrip | 트레이 아이콘 우클릭 메뉴 (열기 / 닫기) | [PlannerForm.cs:183](PlannerForm.cs#L183) |
| `timerAlarm` | Timer | 10초마다 알릴 일정이 있는지 확인 (`Interval = 10000`) | [PlannerForm.cs:159](PlannerForm.cs#L159) |
| `toolTip1` | ToolTip | 달력·버튼·목록에 마우스를 올리면 설명이 뜸. 디자이너에서 각 컨트롤 속성 창의 "toolTip1의 ToolTip" 칸에 글자를 적으면 됨 | — |

## 일정 추가·수정 창

![일정 수정 창](../../../images/14-schedule-dialog.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `txtTitle` | TextBox | 제목 (비어 있으면 ErrorProvider) | [ScheduleDialog.cs:43](ScheduleDialog.cs#L43) |
| 2 | `dtpDate` | DateTimePicker | 날짜 (`Format = Short`) | — |
| 3 | `dtpTime` | DateTimePicker | 시간만 (`Format = Custom`, `CustomFormat = HH:mm`, `ShowUpDown = True` → 달력 대신 ▲▼) | — |
| 4 | `cboRemind` | ComboBox | 알림 (없음 / 정각 / 10분 전 / 30분 전 / 1시간 전 / 하루 전) | [PlannerModels.cs:23](PlannerModels.cs#L23) |
| 5 | `txtMemo` | TextBox | 메모 (`Multiline`) | — |
| 6 | `btnOk` | Button | 저장 | 〃 1번 |
| 7 | `btnCancel` | Button | 취소 | — |

날짜 칸과 시간 칸은 따로 고르고, 저장할 때 `날짜.Date + 시간.TimeOfDay`로 합쳐요. → [ScheduleDialog.cs:35](ScheduleDialog.cs#L35)

## 기능 흐름 따라가기

**알림이 뜨기까지**

1. `timerAlarm`이 10초마다 `timerAlarm_Tick` 실행
2. `PlannerService.DueReminders(일정들, 지금)`이 "알림 시각이 지났고, 아직 안 알렸고, 완료 안 했고, 일정 시각에서 1시간 넘게 지나지 않은 것"만 고름 ([PlannerModels.cs:33](PlannerModels.cs#L33))
3. 고른 일정에 `Notified = true` 표시하고 저장 → 같은 알림이 또 뜨지 않음
4. `notifyIcon1.ShowBalloonTip(...)`으로 풍선 알림

**트레이로 숨기기**

1. 최소화 버튼 → 폼의 `Resize` 이벤트 → `WindowState == Minimized`이고 `chkTray`가 켜져 있으면 `Hide()`
2. 트레이 아이콘 더블클릭 → `Show()` + `WindowState = Normal` + `Activate()`
3. 창을 닫을 때 `notifyIcon1.Visible = false` — 안 하면 프로그램이 끝나도 아이콘이 잠깐 남아 있어요 ([PlannerForm.cs:193](PlannerForm.cs#L193))

**체크(완료) 처리에서 조심할 점**: `ItemCheck`는 체크가 바뀌기 "직전"에 와요. 그래서 바뀔 값은 `e.NewValue`로 읽고, 이 안에서 목록(`Items`)을 다시 채우면 오류가 나서 라벨만 갱신해요.

## 직접 해 보기

- 완료한 일정은 회색 글씨로 보이게 하기 (힌트: `CheckedListBox`는 줄마다 색을 못 바꿔서 `ListView` + `CheckBoxes = True`로 바꿔야 해요)
- 알림 풍선을 클릭하면 그 일정이 있는 날짜로 이동하기 (`notifyIcon1.BalloonTipClicked`)
- "매주 반복" 체크박스 추가하기
- 오늘 남은 일정 수를 트레이 아이콘 글자(`notifyIcon1.Text`)에 보여 주기
