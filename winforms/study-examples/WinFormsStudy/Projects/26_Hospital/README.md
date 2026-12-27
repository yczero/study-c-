# 26 동네 병원 프로그램 (UI 모음)

[← 예제 모음으로](../../../README.md) · **읽을거리** → [컨트롤 사전](CONTROLS.md) · [UI를 만드는 생각법](GUIDE.md)

작은 병원에서 쓰는 프로그램이에요. 접수 창구, 진료실, 예약, 통계, 대기실 전광판이 한 프로그램 안에 있어요. 이 예제의 목적은 하나예요. **WinForms 컨트롤을 되도록 많이, 그 컨트롤이 진짜로 어울리는 자리에 써 보는 것.**

- 서버도 DB도 없어요. **F5만 누르면** 바로 실행돼요.
- 자료는 `%AppData%\WinFormsStudy\hospital.json` 파일 하나에 저장돼요. 처음 실행하면 지어낸 환자 14명과 진료 기록이 들어 있어요.
- 다시 처음부터 하고 싶으면 프로그램을 끄고 그 파일을 지우세요.

> 연습용이에요. 환자 이름과 전화번호는 모두 지어낸 것이고, 진짜 환자 정보를 넣으면 안 돼요. 저장 파일이 암호화되지 않아요.

## 어떤 순서로 읽을까

| 순서 | 무엇을 | 왜 |
| --- | --- | --- |
| 1 | 이 README의 [따라 해 보기](#따라-해-보기) | 먼저 써 봐야 코드가 무슨 말인지 보여요. 회사에서는 그림만 따라가도 돼요 |
| 2 | 화면마다 있는 번호 표 | 번호 → 컨트롤 이름 → 코드 줄 |
| 3 | [컨트롤 사전](CONTROLS.md) | 궁금한 컨트롤을 찾아보기. 한꺼번에 다 읽지 않아도 돼요 |
| 4 | [UI를 만드는 생각법](GUIDE.md) | "왜 이렇게 배치했지?", "왜 이벤트가 두 번 오지?" 같은 이야기 |
| 5 | [직접 해 보기](#직접-해-보기) | 쉬운 것부터 |

## 파일

화면 하나가 파일 두 개예요. `.Designer.cs`는 배치, 그냥 `.cs`는 동작.

| 파일 | 하는 일 |
| --- | --- |
| [HospitalForm.cs](HospitalForm.cs) | 메인 창: 메뉴, 도구 모음, 의사 목록, 탭, 아래 상태 줄, 음성, 예약 알림 |
| [ReceptionView.cs](ReceptionView.cs) | 접수 탭: 환자 정보, 접수하기, 환자 목록, 오늘 접수 |
| [ExamView.cs](ExamView.cs) | 진료 탭: 부르기, 상태, 아픈 곳, 진료 기록, 처방 |
| [ReservationView.cs](ReservationView.cs) | 예약 탭: 달력, 예약 넣기 · 취소 |
| [StatsView.cs](StatsView.cs) · [BarChart.cs](BarChart.cs) | 통계 탭과 직접 그리는 막대 차트 |
| [BoardForm.cs](BoardForm.cs) | 대기실 전광판 (따로 뜨는 창, 전체 화면) |
| [SettingsDialog.cs](SettingsDialog.cs) · [HistoryDialog.cs](HistoryDialog.cs) · [PrescriptionDialog.cs](PrescriptionDialog.cs) | 설정, 지난 진료, 처방전 미리 보기 |
| [HospitalModels.cs](HospitalModels.cs) | 환자 · 접수 · 처방 · 예약 · 설정의 모양 |
| [HospitalStore.cs](HospitalStore.cs) | **규칙과 저장 전부**. 화면은 여기에 부탁만 해요 |

네 탭은 `UserControl`이에요. 전부 메인 창 하나에 넣으면 코드가 천 줄이 넘어서 찾기 어려워요. 탭마다 나누면 "진료 화면을 고치려면 ExamView"처럼 바로 알 수 있어요.

## 따라 해 보기

아침에 병원 문을 열었다고 생각하고 해 보세요.

**1막. 새 환자가 왔어요**

1. 메뉴에서 **26**을 눌러요. 왼쪽에 의사 목록이 있고, 이름 옆에 `(대기 2)`처럼 기다리는 사람 수가 보여요.
2. **Ctrl+N** (또는 ＋ 새 환자)을 누르고 아무것도 안 쓴 채 **저장**을 눌러 보세요. 틀린 칸 옆에 빨간 표시가 세 개 떠요. 표시 위에 마우스를 올리면 이유가 나와요.
3. 이름을 쓰고, 생년월일 칸에 `19900230`을 쳐 보세요. `-`는 저절로 들어가요. 2월 30일은 없는 날이라 저장이 안 돼요. `19900228`로 고치세요.
4. 전화번호를 쓰고 저장하면 차트 번호가 생기고 오른쪽 목록에서 그 환자가 골라져요.
5. 증상에서 기침과 발열을 체크하고, 담당 의사를 고르고 **접수하기**. 왼쪽 의사 목록의 대기 숫자가 바로 바뀌어요.
6. **접수하기**를 한 번 더 눌러 보세요. "이미 접수되어 있어요"라고 막아 줘요.

**2막. 진료실**

7. 도구 모음의 **전광판 → 창으로 보기**를 눌러 옆에 두세요.
8. 왼쪽에서 **김하늘**을 고르고 **F5**. 전광판에 환자 이름이 6초 동안 크게 뜨고, 스피커에서 이름을 불러요. 이름 가운데 글자는 `*`로 가려져요.
9. 통증 막대를 끌어 보고, 체온을 38도 이상으로 올려 보세요. 빨간 글자로 알려 줘요.
10. 몸 그림에서 아픈 곳을 눌러 점을 찍고, 같은 점을 다시 눌러 지워 보세요.
11. 진료 기록을 쓰고, 몇 글자를 골라 **가**(굵게)나 글자 색을 바꿔 보세요. 아래의 자주 쓰는 말 버튼을 누르면 커서 자리에 들어가요.
12. 처방 표의 맨 아래 줄에서 약을 고르면 줄이 하나 늘어요. "며칠" 칸에 `999`를 치고 다른 칸으로 가 보세요. 못 떠나요. **Esc**를 누르면 원래 값으로 돌아와요.
13. **처방전 보기…** 에서 크기 막대를 끌어 보세요. 진짜 처방전처럼 생긴 종이가 커져요.
14. 진료를 끝내지 말고 왼쪽에서 **다른 의사**를 골랐다가 다시 **김하늘**로 돌아와 보세요. 쓰던 글이 그대로 있어요.
15. **진료 끝**을 누르면 아래쪽 막대가 한 칸 차요.

**3막. 예약과 통계**

16. **Ctrl+3**(예약). 굵은 날짜가 예약이 있는 날이에요. 내일을 고르고, 환자 칸에 이름 첫 글자를 쳐 보세요. 찾아서 채워 줘요.
17. 김하늘 의사로 10:10 예약을 넣어 보세요. 10:00 예약과 겹쳐서 거절돼요. 15:00로 바꾸면 돼요.
18. 아래의 **크게 / 표**를 눌러 보세요. 같은 목록이 모양만 바뀌어요.
19. **Ctrl+4**(통계). 의사별 · 시간대별 · 증상별을 눌러 보고, 막대 굵기를 끌어 보세요.
20. **파일 → 설정**에서 병원 이름과 전광판 배경색을 바꿔 보세요. 창 제목과 전광판이 바로 바뀌어요.

> 다음 날 다시 켜면 오늘 접수가 비어 있어요. 어제 접수는 "오늘"이 아니니까요. 1막부터 직접 접수해서 채우면 돼요.

아래 그림은 모두 **실제로 실행해서 찍은 화면**이에요. 빨간 번호는 표의 번호와 같아요.

## 메인 창

![메인 창](../../../images/26-main.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `menuStrip1` | MenuStrip | 파일 · 업무 · 보기. 단축키가 메뉴 오른쪽에 보여요 | [HospitalForm.Designer.cs:210](HospitalForm.Designer.cs#L210) |
| 2 | `toolStrip1` | ToolStrip | 자주 쓰는 일. 전광판은 눌러서 펼치는 단추(ToolStripDropDownButton) | [HospitalForm.Designer.cs:141](HospitalForm.Designer.cs#L141) |
| 3 | `tstFind` | ToolStripTextBox | 한 글자 칠 때마다 환자 목록을 걸러요. 이름이나 전화번호 | [HospitalForm.cs:123](HospitalForm.cs#L123) |
| 4 | `treeDoctors` | TreeView | 진료과 → 의사. 동그라미는 진료 중(초록) · 기다림(주황) · 없음(회색) | [HospitalForm.cs:66](HospitalForm.cs#L66) |
| 5 | `tabMain` | TabControl | 탭 네 개. 탭마다 UserControl 하나를 끼워요 | [HospitalForm.cs:30](HospitalForm.cs#L30) |
| 6 | `lblMessage` | ToolStripStatusLabel | 방금 한 일. `Spring = true`라서 남는 자리를 다 차지해요 | [HospitalForm.cs:107](HospitalForm.cs#L107) |
| 7 | `prgToday` | ToolStripProgressBar | 오늘 진료가 얼마나 끝났나 | [HospitalForm.cs:103](HospitalForm.cs#L103) |
| 8 | `lblClock` | ToolStripStatusLabel | 시계. `timer1`이 1초마다 고쳐요 | [HospitalForm.cs:200](HospitalForm.cs#L200) |

왼쪽 목록과 탭 사이의 경계는 `SplitContainer`라서 끌어서 넓힐 수 있어요.

![메뉴](../../../images/26-menu.png)

- `백업 저장(&S)…`의 `&S`는 메뉴가 열렸을 때 S 키로 누를 수 있다는 뜻이에요. 화면에는 `(S)`로 보여요.
- 끝의 `…`은 "누르면 창이 하나 더 열려요"라는 약속이에요. 끝내기에는 없죠?
- 보기 메뉴의 접수 · 진료 · 예약 · 통계는 이벤트 하나(`mniTab_Click`)를 같이 써요. 몇 번째 메뉴인지가 곧 몇 번째 탭인지예요. → [HospitalForm.cs:130](HospitalForm.cs#L130)

## 접수 탭

![접수 탭](../../../images/26-reception.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `txtName` | TextBox | 이름. 비어 있을 때 회색 "예: 홍길동"은 `PlaceholderText` | [ReceptionView.Designer.cs:177](ReceptionView.Designer.cs#L177) |
| 2 | `mtbBirth` | MaskedTextBox | 숫자만, 정해진 모양으로. `Mask = "0000-00-00"` | [ReceptionView.Designer.cs:186](ReceptionView.Designer.cs#L186) |
| 3 | `rdoFemale` · `rdoMale` | RadioButton | 둘 중 하나. 같은 상자(FlowLayoutPanel) 안에서만 서로 꺼져요 | [ReceptionView.Designer.cs:195](ReceptionView.Designer.cs#L195) |
| 4 | `mtbPhone` | MaskedTextBox | `MaskCompleted`로 다 채웠는지 확인 | [ReceptionView.cs:135](ReceptionView.cs#L135) |
| 5 | `txtMemo` | TextBox | 여러 줄(`Multiline`). 진료 탭 위쪽에 ※로 보여요 | [ReceptionView.Designer.cs:227](ReceptionView.Designer.cs#L227) |
| 6 | `btnSave` | Button | 칸을 확인하고 저장 | [ReceptionView.cs:126](ReceptionView.cs#L126) |
| 7 | `clbSymptoms` | CheckedListBox | 여러 개 고르기. `CheckOnClick = true`가 아니면 두 번 눌러야 체크돼요 | [ReceptionView.Designer.cs:300](ReceptionView.Designer.cs#L300) |
| 8 | `cboDoctor` | ComboBox | 하나 고르기. `Doctor` 객체를 통째로 넣고 `ToString()`이 글자가 돼요 | [HospitalModels.cs:8](HospitalModels.cs#L8) |
| 9 | `chkFirst` | CheckBox | 초진. 지난 진료가 없으면 저절로 체크 | [ReceptionView.cs:116](ReceptionView.cs#L116) |
| 10 | `btnRegister` | Button | 접수. 환자를 고르기 전에는 꺼져 있어요 | [ReceptionView.cs:147](ReceptionView.cs#L147) |
| 11 | `lvPatients` | ListView | 환자 목록. 제목을 누르면 정렬, 또 누르면 거꾸로 | [ReceptionView.cs:72](ReceptionView.cs#L72) |
| 12 | `lvToday` | ListView | 오늘 접수. 상태별로 묶어서(`Groups`) 보여요 | [ReceptionView.cs:159](ReceptionView.cs#L159) |

![틀린 칸 표시](../../../images/26-error.png)

`ErrorProvider`가 틀린 칸 옆에 빨간 표시를 붙여요. 세 곳이 틀렸다고 메시지 상자를 세 번 띄우지 않아도 돼요. → [ReceptionView.cs:131](ReceptionView.cs#L131)

![오른쪽 클릭 메뉴](../../../images/26-context.png)

`ContextMenuStrip`은 목록에 `ContextMenuStrip = cmsToday`라고 연결만 하면 오른쪽 클릭에 열려요. 열리기 직전 `Opening` 이벤트에서 고른 줄이 없으면 취소하고, 이미 끝난 접수면 "접수 취소"를 꺼요. → [ReceptionView.cs:171](ReceptionView.cs#L171)

## 진료 탭

![진료 탭](../../../images/26-exam.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `pnlHead` | Panel | 지금 환자 + 부르기 · 다시 부르기 · 진료 끝 | [ExamView.cs:57](ExamView.cs#L57) |
| 2 | `lstWaiting` | ListBox | 기다리는 환자. 한 줄을 직접 그려요 (`DrawMode`) | [ExamView.cs:151](ExamView.cs#L151) |
| 3 | `picBody` | PictureBox | 몸 그림. 누른 자리를 0~1 비율로 저장 | [ExamView.cs:214](ExamView.cs#L214) |
| 4 | `trkPain` | TrackBar | 통증 0~10. 정확한 숫자보다 "대충 이만큼"에 어울려요 | [ExamView.cs:172](ExamView.cs#L172) |
| 5 | `numTemp` · `numHigh` · `numLow` | NumericUpDown | 체온은 0.1씩(`DecimalPlaces`, `Increment`), 혈압은 1씩 | [ExamView.Designer.cs:241](ExamView.Designer.cs#L241) |
| 6 | `lblVitalNote` | Label | 38도 이상, 혈압 140/90 이상이면 빨간 글자 | [ExamView.cs:172](ExamView.cs#L172) |
| 7 | `lnkHistory` | LinkLabel | 지난 진료 창 열기 | [ExamView.cs:262](ExamView.cs#L262) |
| 8 | `tsNote` | ToolStrip | 굵게 · 밑줄 · 글자 색 · 글꼴 · 되돌리기 | [ExamView.cs:233](ExamView.cs#L233) |
| 9 | `rtbNote` | RichTextBox | 글자마다 모양이 다를 수 있는 글 상자 | [ExamView.cs:242](ExamView.cs#L242) |
| 10 | `flpPhrases` | FlowLayoutPanel | 자주 쓰는 말 버튼. 자리가 모자라면 저절로 다음 줄 | [ExamView.cs:22](ExamView.cs#L22) |
| 11 | `dgvRx` | DataGridView | 처방 표. 콤보박스 칸 · 숫자 칸 · 버튼 칸이 섞여 있어요 | [ExamView.cs:291](ExamView.cs#L291) |
| 12 | `btnPrescription` | Button | 처방전 미리 보기 | [ExamView.cs:332](ExamView.cs#L332) |

![지난 진료](../../../images/26-history.png)

지난 진료 창이에요. 1번 `ListBox`에는 `Visit` 객체가 들어 있고, `Format` 이벤트에서 "날짜 의사" 글자로 바꿔요. 2번 `RichTextBox`는 읽기 전용이에요. → [HistoryDialog.cs:14](HistoryDialog.cs#L14)

![처방전](../../../images/26-prescription.png)

| 번호 | 이름 | 하는 일 | 코드 |
| --- | --- | --- | --- |
| 1 | `preview1` (PrintPreviewControl) | 종이 미리 보기. 25번에서 쓴 `PrintPreviewDialog`의 알맹이만 가져온 것 | [PrescriptionDialog.cs:53](PrescriptionDialog.cs#L53) |
| 2 | `trkZoom` (TrackBar) | 크기. 처음에는 창에 맞는 크기(`AutoZoom`) | [PrescriptionDialog.cs:65](PrescriptionDialog.cs#L65) |
| 3 | `btnPrint` | 프린터 고르는 창(`PrintDialog`) → 인쇄 | [PrescriptionDialog.cs:67](PrescriptionDialog.cs#L67) |

## 예약 탭

![예약 탭](../../../images/26-reservation.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `calDays` | MonthCalendar | 날짜 고르기. 예약 있는 날은 굵게(`BoldedDates`) | [ReservationView.cs:27](ReservationView.cs#L27) |
| 2 | `cboPatient` | ComboBox | 이름을 치면 찾아서 채워 줘요 (`AutoCompleteMode`) | [ReservationView.Designer.cs:93](ReservationView.Designer.cs#L93) |
| 3 | `dtpTime` | DateTimePicker | 시각만. `CustomFormat = "HH:mm"`, `ShowUpDown = true` | [ReservationView.Designer.cs:128](ReservationView.Designer.cs#L128) |
| 4 | `dudLength` | DomainUpDown | 정해진 글자 중에서 위아래로 고르기 | [ReservationView.Designer.cs:147](ReservationView.Designer.cs#L147) |
| 5 | `btnReserve` | Button | 겹치는지 · 문 여는 시간인지 확인하고 예약 | [ReservationView.cs:65](ReservationView.cs#L65) |
| 6 | `lvReservations` | ListView | 의사별로 묶은 예약. 여기서는 `View.Tile` | [ReservationView.cs:25](ReservationView.cs#L25) |
| 7 | `rdoTile` · `rdoDetails` | RadioButton | 버튼처럼 생긴 라디오버튼(`Appearance.Button`) | [ReservationView.cs:53](ReservationView.cs#L53) |
| 8 | `btnArrive` · `btnCancel` | Button | 오늘 예약이면 접수로 넘기기, 취소하기 | [ReservationView.cs:59](ReservationView.cs#L59) |

## 통계 탭

![통계 탭](../../../images/26-stats.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `rdoDoctor` ~ `rdoSymptom` | RadioButton | 무엇으로 나눌까 | [StatsView.cs:24](StatsView.cs#L24) |
| 2 | `cboPeriod` | ComboBox | 기간 | [StatsView.cs:8](StatsView.cs#L8) |
| 3 | `chkValues` | CheckBox | 막대 위 숫자 | [StatsView.cs:45](StatsView.cs#L45) |
| 4 | `hsbWidth` | HScrollBar | 막대 굵기. 끌면 바로 바뀌어요 | [StatsView.cs:47](StatsView.cs#L47) |
| 5 | `chart1` | BarChart (직접 만든 컨트롤) | 막대 차트 | [BarChart.cs:18](BarChart.cs#L18) |
| 6 | `dgvStats` | DataGridView | 목록을 `DataSource`에 넣기만 하면 표가 돼요 | [StatsView.cs:39](StatsView.cs#L39) |
| 7 | `btnCsv` | Button | 엑셀에서 열 수 있는 파일로 저장 | [StatsView.cs:49](StatsView.cs#L49) |

## 전광판

![전광판](../../../images/26-board.png)

| 번호 | 이름 | 하는 일 | 코드 |
| --- | --- | --- | --- |
| 1 · 2 | `lblHospital` · `lblClock` | 병원 이름과 시계 | [BoardForm.cs:56](BoardForm.cs#L56) |
| 3 | 의사 칸 (TableLayoutPanel에 코드로 넣음) | 지금 진료 중인 분과 다음 분들 | [BoardForm.cs:24](BoardForm.cs#L24) |
| 4 | `lblNotice` | 흘러가는 글자. 타이머가 30ms마다 조금씩 왼쪽으로 | [BoardForm.cs:80](BoardForm.cs#L80) |

![부르는 화면](../../../images/26-board-call.png)

환자를 부르면 표 위에 겹쳐 둔 커다란 `Label`을 6초 동안 보여 줘요. 이름은 `Mask`가 가운데를 가려요. 대기실에서는 모르는 사람도 화면을 보니까요. → [BoardForm.cs:52](BoardForm.cs#L52)

**전체 화면**은 테두리를 없애고(`FormBorderStyle.None`) 창을 모니터 크기로 맞추는 거예요. 모니터가 두 개면 메인 창이 없는 쪽에 떠요. Esc로 나와요. → [BoardForm.cs:90](BoardForm.cs#L90)

## 설정

![설정](../../../images/26-settings.png)

이 화면에는 비밀이 있어요. 병원 이름 칸, 색 고르는 칸, True/False 칸을 **아무도 만들지 않았어요.** `PropertyGrid`에 설정 객체를 넣으면 속성을 읽어서 저절로 만들어 줘요. → [SettingsDialog.cs:14](SettingsDialog.cs#L14)

```csharp
[Category("1. 병원"), DisplayName("병원 이름"), Description("창 제목 · 전광판 · 처방전에 나와요.")]
public string HospitalName { get; set; } = "푸른숲 의원";
```

`Category`가 묶음 제목, `DisplayName`이 왼쪽 이름, `Description`이 아래쪽 설명이 돼요. → [HospitalModels.cs:74](HospitalModels.cs#L74)

설정 원본이 아니라 **복사본**을 넣은 것도 보세요. 고치다가 취소를 누르면 복사본만 버리면 돼요. → [SettingsDialog.cs:13](SettingsDialog.cs#L13)

## 기능 흐름 따라가기

**1. 접수하면 왜 다른 화면도 바뀔까** ([HospitalStore.cs:25](HospitalStore.cs#L25))

```
접수하기 버튼 → store.Register(…) → 저장 → Changed 이벤트
                                              ├→ 접수 탭: 오늘 접수 목록 다시
                                              ├→ 진료 탭: 기다리는 환자 다시
                                              ├→ 메인 창: 의사 옆 (대기 n), 진행 막대
                                              ├→ 통계 탭: 차트와 표
                                              └→ 전광판: 다음 분
```

접수 탭은 전광판이 있는지도 몰라요. `HospitalStore`에 "접수해 주세요"라고 할 뿐이에요. 저장소는 일이 끝나면 `Changed`를 울리고, 듣고 있던 화면들이 **자기 것만** 다시 그려요. 화면을 하나 더 만들어도 접수 탭은 고칠 필요가 없어요.

**2. 규칙은 누가 지킬까** ([HospitalStore.cs:111](HospitalStore.cs#L111))

"이미 접수했으면 안 됨", "진료 중이면 다음 환자를 못 부름" 같은 규칙은 모두 `HospitalStore`에 있어요. 안 되면 `HospitalException`에 이유를 적어 던지고, 화면은 그 글자를 그대로 보여 줘요. 화면 쪽 코드는 이렇게 짧아져요.

```csharp
if (HospitalUi.Try(this, () => _store.CancelVisit(v))) Message?.Invoke("취소했어요.");
```

`Try`가 오류를 잡아서 메시지 상자를 띄우고 성공했는지 알려 줘요. → [HospitalForm.cs:228](HospitalForm.cs#L228)

**3. 쓰던 글은 언제 저장될까** ([ExamView.cs:119](ExamView.cs#L119))

글자를 칠 때마다 저장하지 않아요. 탭을 옮길 때, 다른 의사를 고를 때, 창을 닫을 때 저장해요. **진료 끝**도 마찬가지고요. `Collect`가 화면의 값을 데이터로 옮기고, `LoadVisit`은 거꾸로 데이터를 화면에 옮겨요. 이 둘이 짝이에요. → [ExamView.cs:107](ExamView.cs#L107)

**4. 처방 표에 틀린 숫자를 막는 두 겹** ([ExamView.cs:291](ExamView.cs#L291))

- 첫째 겹: 칸을 떠나려는 순간 `CellValidating`에서 확인하고, 틀리면 `e.Cancel = true`로 못 떠나게 해요.
- 둘째 겹: 그런데 칸을 **떠나지 않고** 단축키로 탭을 옮기면 첫째 겹이 불리지 않아요. 그래서 값을 꺼낼 때 `Limit`으로 한 번 더 맞춰요. → [ExamView.cs:276](ExamView.cs#L276)

이렇게 이벤트를 비켜 가는 길이 있는지 생각해 보는 게 UI 만들기의 절반이에요.

**5. 파일을 안전하게 저장하기** ([HospitalStore.cs:59](HospitalStore.cs#L59))

임시 파일에 다 쓴 다음 이름을 바꿔요. 쓰는 도중에 컴퓨터가 꺼져도 원래 파일은 멀쩡해요. 저장 파일이 망가져 있으면 지우지 않고 `.bad`로 이름을 바꿔 남겨 두고 새로 시작해요. → [HospitalStore.cs:39](HospitalStore.cs#L39)

**6. 이름 부르기** ([HospitalForm.cs:180](HospitalForm.cs#L180))

윈도우에 들어 있는 음성 기능(SAPI)을 불러 써요. 설치할 것이 없어요. `Speak`에 1을 주면 다 읽을 때까지 기다리지 않아서 화면이 멈추지 않아요. 설정에서 끌 수 있어요.

## 확인한 것

프로그램으로 화면을 띄우고 눌러 보면서 아래를 확인했어요. (모두 통과)

- 규칙: 같은 환자 두 번 저장, 두 번 접수, 진료 중에 또 부르기, 겹치는 예약, 문 닫은 뒤 예약, 지난 시각 예약을 모두 막음. 바로 이어지는 예약(10:00~10:30 다음 10:30)은 됨
- 만 나이: 생일 전날과 당일, 2월 29일에 태어난 사람
- 저장 → 다시 열기: 처방 · 아픈 곳 · 체온 · 설정 색이 그대로. 엉뚱한 파일을 백업으로 불러오면 거절하고 지금 자료는 그대로
- 접수: 빈 칸과 2월 30일 거절, 전화번호 일부로 찾기, 나이순 정렬
- 진료: 부르면 전광판에 크게 뜨고 6초 뒤 사라짐, 굵은 글자, 처방 합계, 999일 거절, 다른 의사에게 갔다 와도 쓰던 글이 그대로
- 전체 화면으로 바꾸고 Esc로 나오기

**확인하지 못한 것**: 스피커로 나오는 소리(음성 기능이 있는지까지만 봤어요), 종이 인쇄, 10분 전 예약 알림 풍선, 모니터 두 개, 파일 고르는 창을 손으로 눌러 보기.

## 직접 해 보기

**쉬워요**
- `Symptoms`와 `Drugs`에 하나씩 더하기. 어디 한 곳만 고치면 되는지 찾아보세요. ([HospitalStore.cs:13](HospitalStore.cs#L13))
- 자주 쓰는 말 버튼 하나 늘리기 ([ExamView.cs:8](ExamView.cs#L8))
- 전광판 글자 흐르는 속도 바꾸기: `Left`를 빼는 값과 `Interval` 중 무엇을 바꾸는 게 부드러울까요?

**보통이에요**
- 설정에 "부르는 글자를 보여 줄 시간(초)"을 넣기. 속성 하나를 더하면 설정 화면은 저절로 생겨요. 전광판의 `6`만 바꾸면 돼요.
- 환자 목록 오른쪽 클릭 메뉴에 "이 환자로 예약하기" 넣기
- 진료 기록에 기울임(Italic) 버튼 더하기
- 접수 목록에서 초진 환자만 보기 CheckBox

**어려워요**
- 기다리는 환자를 끌어서 순서 바꾸기 (21번 칸반의 드래그 앤 드롭)
- 처방이 많을 때 두 장으로 나눠 인쇄 (`HasMorePages`)
- 저장소를 24 · 25번처럼 파이썬 서버로 바꾸기. `HospitalStore`의 메서드 이름을 그대로 두면 화면은 얼마나 고쳐야 할까요?
