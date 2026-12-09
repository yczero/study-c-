# 18 생산 현황 대시보드 + 보고서 인쇄 (미니 프로젝트)

[← 예제 모음으로](../../../README.md)

공장 라인 4개의 생산량을 실시간 현황판으로 보고, 근무가 끝나면 **일일 보고서를 인쇄**해요. 실제 설비 대신 프로그램이 생산량을 흉내 내요(10분씩 진행, 08:00~17:00). 가끔 설비 점검으로 라인이 멈추기도 해요.

**새로 나오는 것**
- **인쇄**
  - `PrintDocument`로 종이에 그리기
  - `PrintPreviewDialog`로 미리보기, `PrintDialog`로 프린터 고르기
  - **쪽 나누기**: `e.HasMorePages`로 내용이 넘치면 다음 쪽에 이어 쓰기
  - 표와 결재란을 선으로 직접 그리기
- **그리는 코드 하나를 화면과 종이에 같이 쓰기**: `ProductionChart.Draw`를 대시보드와 보고서가 함께 써요
- **차트 직접 그리기**: 막대, 목표 점선, 누적 달성률 꺾은선, 왼쪽·오른쪽 눈금 두 개
- **실시간 갱신**: `Timer`로 10분씩 진행하고, 카드·차트·표·상태줄을 한 번에 다시 그리기
- **경고 색**: 기준을 넘으면 카드 테두리, 표 글자, 알림 목록에 표시
- **DataGridView `CellFormatting`**: 값은 그대로 두고 보이는 색만 바꾸기

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [ProductionModels.cs](ProductionModels.cs) | 라인 데이터, 경고 기준, 10분 생산 흉내 (화면 코드 없음) |
| [ProductionDashboardForm.cs](ProductionDashboardForm.cs) | 대시보드 (진행, 갱신, 라인 고르기, 미리보기·인쇄) |
| [ProductionDashboardForm.Designer.cs](ProductionDashboardForm.Designer.cs) | 대시보드 배치. `card1 = new LineCard();`, `chart = new ProductionChart();` |
| [LineCard.cs](LineCard.cs) | **라인 카드 컨트롤** (OnPaint로 그림, 누르면 Click) |
| [ProductionChart.cs](ProductionChart.cs) | **차트 컨트롤** + 화면·종이 공용 `static Draw` |
| [DailyReportDocument.cs](DailyReportDocument.cs) | **인쇄할 보고서** (`PrintDocument`를 물려받음, 쪽 나누기) |

- 저장하는 파일은 없어요. [처음부터]를 누르면 새로운 하루가 시작돼요.
- 프린터가 없어도 미리보기는 돼요. 다만 Windows에 프린터가 하나도 없으면 안내 창이 떠요. 보통은 "Microsoft Print to PDF"가 있어서, 인쇄를 누르면 PDF로 저장돼요.

## 대시보드

![생산 현황 대시보드](../../../images/18-dashboard.png)

13:30, 차트는 3라인을 고른 상태예요.

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `btnRun` | ToolStripButton | 시작 / 멈춤 (`timer.Start()` / `Stop()`) | [ProductionDashboardForm.cs:94](ProductionDashboardForm.cs#L94) |
| 2 | `cboSpeed` | ToolStripComboBox | 속도. 고르면 `timer.Interval`이 1000 / 300 / 100밀리초로 바뀜 | [ProductionDashboardForm.cs:104](ProductionDashboardForm.cs#L104) |
| 3 | `btnReset` | ToolStripButton | 처음부터 (08:00, 새 하루) | [ProductionDashboardForm.cs:40](ProductionDashboardForm.cs#L40) |
| 4 | `cboLine` | ToolStripComboBox | 차트에 보일 라인 (전체 / 1~4라인). 카드를 눌러도 바뀜 | [ProductionDashboardForm.cs:117](ProductionDashboardForm.cs#L117) |
| 5 | `btnPreview` | ToolStripButton | 인쇄 미리보기 | [ProductionDashboardForm.cs:196](ProductionDashboardForm.cs#L196) |
| 6 | `btnPrint` | ToolStripButton | 인쇄 (프린터 고르는 창 → 인쇄) | [ProductionDashboardForm.cs:209](ProductionDashboardForm.cs#L209) |
| 7 | `lblClock` | ToolStripLabel | 지금 시각. `Alignment = Right`라서 오른쪽 끝에 붙음 | [ProductionDashboardForm.cs:128](ProductionDashboardForm.cs#L128) |
| 8 | `card1` | **LineCard (내가 만든 컨트롤)** | 라인 카드. 테두리 색 = 경고 단계, 큰 글자 = 달성률 | [LineCard.cs:34](LineCard.cs#L34) |
| 9 | `card3` | LineCard | **고른 카드**는 배경이 파랗고 테두리가 굵어요. 같은 카드를 또 누르면 전체로 | [ProductionDashboardForm.cs:111](ProductionDashboardForm.cs#L111) |
| 10 | `chart` | **ProductionChart (내가 만든 컨트롤)** | 시간대별 생산. 막대 색: 목표의 90% 이상 파랑, 70% 미만 빨강, 진행 중인 시간은 연한 색 | [ProductionChart.cs:49](ProductionChart.cs#L49) |
| 11 | `lstAlerts` | ListBox | 알림. 정지·재가동, 그리고 경고 단계가 **올라갈 때만** 남겨요 | [ProductionDashboardForm.cs:63](ProductionDashboardForm.cs#L63) |
| 12 | `grid` | DataGridView | 라인별 표. 달성률·상태 칸 글자색 = 경고 색 | [ProductionDashboardForm.cs:165](ProductionDashboardForm.cs#L165) |
| 13 | `lblSummary` | ToolStripStatusLabel | 전체 생산 / 목표, 주의·위험 라인 수 | [ProductionDashboardForm.cs:161](ProductionDashboardForm.cs#L161) |

**경고 기준** ([ProductionModels.cs:47](ProductionModels.cs#L47))

| 단계 | 기준 |
| --- | --- |
| 위험 (빨강) | 정지 중, 또는 달성률 70% 미만, 또는 불량률 3% 이상 |
| 주의 (주황) | 달성률 90% 미만, 또는 불량률 1.5% 이상 |
| 정상 (초록) | 그 밖 (시작하고 30분 동안은 숫자가 작아서 판단 안 함) |

3라인은 달성률이 85%인데도 **위험**이에요. 불량률이 3.2%라서 그래요(카드 아래 빨간 글자).

### 근무가 끝난 뒤 (17:00, 전체 라인)

![근무 종료](../../../images/18-dashboard-end.png)

17:00이 되면 타이머가 스스로 멈추고, 알림 맨 위에 "근무 종료"가 남아요. ([ProductionDashboardForm.cs:73](ProductionDashboardForm.cs#L73))

## 인쇄 미리보기

![인쇄 미리보기](../../../images/18-preview.png)

`PrintPreviewDialog`는 WinForms에 들어 있는 창이라, `Document`만 넣어 주면 위쪽 도구(인쇄, 확대, 여러 쪽 보기, 쪽 번호)가 다 있어요. ([ProductionDashboardForm.cs:199](ProductionDashboardForm.cs#L199))

### 보고서 (실제 쪽 모양)

| 1쪽: 결재란, 라인별 실적, 차트 | 2쪽: 시간대별 표, 알림 기록 |
| --- | --- |
| ![보고서 1쪽](../../../images/18-report-p1.png) | ![보고서 2쪽](../../../images/18-report-p2.png) |

1쪽 차트는 대시보드 차트와 **같은 코드**로 그렸어요. 화면 차트와 모양이 같은지 비교해 보세요.

## 기능 흐름 따라가기

**1. 10분 진행** (`timer` Tick마다 한 번)

1. `timer_Tick` → `Advance()` ([ProductionDashboardForm.cs:55](ProductionDashboardForm.cs#L55))
2. `ProductionService.Step`: 라인마다 10분 몫을 만들어요. 시간당 목표 ÷ 6에서 75%~115%로 흔들고, 불량도 확률로 정해요. 10분마다 2% 확률로 30~60분 설비 점검이 생겨요. ([ProductionModels.cs:65](ProductionModels.cs#L65))
3. 경고 단계를 다시 계산해요. **직전보다 올라간** 라인만 알림을 남겨요. 매번 남기면 목록이 같은 말로 가득 차요.
4. `RefreshAll()`: 시계, 카드 4개, 차트, 표, 상태줄을 한 번에 다시 그려요. ([ProductionDashboardForm.cs:125](ProductionDashboardForm.cs#L125))

> 같은 숫자(seed)로 `new Random(seed)`를 만들면 매번 같은 하루가 나와요. 점검하고 사진을 찍을 때 이걸 써서 늘 같은 화면을 얻었어요. ([ProductionDashboardForm.cs:43](ProductionDashboardForm.cs#L43))

**2. 표 갱신: 줄은 한 번만 만들기** ([ProductionDashboardForm.cs:144](ProductionDashboardForm.cs#L144))

10분마다 `grid.Rows.Clear()` 후 다시 만들면 표가 깜빡이고, 고른 줄과 스크롤도 풀려요. 그래서 줄 수가 같으면 `SetValues`로 값만 바꿔요.

**3. 색은 `CellFormatting`에서** ([ProductionDashboardForm.cs:165](ProductionDashboardForm.cs#L165))

칸 값은 "85.5%" 글자 그대로 두고, 그려지기 직전에 `e.CellStyle`로 글자색과 굵기만 바꿔요.

> 만들면서 겪은 것: 처음에는 고른 줄(1라인)의 색 글자만 검정으로 나왔어요. 선택된 칸은 `ForeColor` 대신 **`SelectionForeColor`**로 그리기 때문이에요. 두 개 다 넣어서 해결했어요.

**4. 인쇄: PrintDocument 흐름** ([DailyReportDocument.cs:47](DailyReportDocument.cs#L47))

```
doc.Print() 또는 미리보기
  → OnBeginPrint   한 번: 쪽 번호·이어 쓸 위치를 0으로
  → OnPrintPage    1쪽: 결재란, 요약표, 차트        → e.HasMorePages = true
  → OnPrintPage    2쪽: 시간대별 표, 알림 기록      → 알림이 남았으면 true
  → OnPrintPage    3쪽: 알림 기록 (이어서) …       → 다 썼으면 false = 끝
```

- `OnPrintPage`는 "지금 몇 쪽인지" 알려 주지 않아요. 그래서 `_page`와 `_alertIndex`를 필드에 기억해 둬요. ([DailyReportDocument.cs:21](DailyReportDocument.cs#L21))
- 미리보기에서 [인쇄]를 누르면 처음부터 다시 그려요. 그래서 `OnBeginPrint`에서 둘을 0으로 돌려야 해요. 안 그러면 두 번째에는 알림이 빈 채로 나와요. ([DailyReportDocument.cs:40](DailyReportDocument.cs#L40))
- 한 줄 쓰기 전에 "이 줄이 쪽 아래를 넘는지"를 보고, 넘으면 `true`를 돌려줘서 다음 쪽으로 넘겨요. ([DailyReportDocument.cs:160](DailyReportDocument.cs#L160))
- 좌표 단위는 **1/100 인치**예요. A4 너비가 약 827이고, `e.MarginBounds`는 여백을 뺀 쓸 수 있는 곳이에요. ([DailyReportDocument.cs:37](DailyReportDocument.cs#L37))

**5. 화면과 종이에 같은 차트** ([ProductionChart.cs:49](ProductionChart.cs#L49))

```cs
// 화면: ProductionChart.OnPaint
Draw(e.Graphics, 컨트롤 영역, ...);
// 종이: DailyReportDocument.DrawSummaryPage
ProductionChart.Draw(g, 종이 위 네모, ...);
```

- `Draw`는 `Graphics`와 네모 한 칸만 받아요. 그래서 어디에 그리는지 몰라도 돼요.
- 대신 글자는 `TextRenderer`가 아닌 **`Graphics.DrawString`**으로 써요. `TextRenderer`는 화면 전용이라, 인쇄 미리보기에서 글자 크기와 위치가 틀어져요. (카드처럼 화면에만 그리는 곳은 `TextRenderer`를 써도 괜찮아요.)

**6. 보는 동안 멈추기** ([ProductionDashboardForm.cs:180](ProductionDashboardForm.cs#L180))

미리보기 창이 떠 있어도 `Timer`는 계속 돌아요. 보는 중에 숫자가 바뀌면 1쪽과 2쪽 내용이 서로 안 맞게 되죠. 그래서 미리보기·인쇄 동안은 타이머를 멈췄다가, 닫으면 원래대로 돌려요. 보고서에는 그 순간의 알림 목록 **복사본**(`[.. _alerts]`)을 넘겨요.

## 직접 해 보기

- [쪽 설정] 버튼 추가: `PageSetupDialog`로 가로/세로, 여백 바꾸기 (`doc.DefaultPageSettings`)
- 보고서에 "라인별 차트" 쪽 추가 (`ProductionChart.Draw`를 4번 호출해서 2×2로 배치)
- 경고가 생기면 카드를 깜빡이게 하기 (Timer 하나 더, 500ms마다 테두리 색 바꾸기)
- 라인별 목표를 바꾸는 설정 창 (`NumericUpDown` 4개, 바꾸면 경고 단계 다시 계산)
- 하루 결과를 CSV로 저장하고, 어제와 비교하는 막대 하나 더 그리기
