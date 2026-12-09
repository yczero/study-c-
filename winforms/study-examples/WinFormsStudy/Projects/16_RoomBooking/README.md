# 16 회의실 예약 시간표 (미니 프로젝트)

[← 예제 모음으로](../../../README.md)

회의실 4개의 하루 시간표를 보고, **빈 칸을 마우스로 끌어서** 예약을 만들어요. 같은 회의실에서 시간이 겹치면 빨갛게 알려 주고 저장을 막아요. 회사에서 흔히 보는 예약표, 근무표, 생산 계획표와 같은 모양이에요.

**새로 나오는 것**
- **`Control`을 물려받아 바닥부터 그리는 내 컨트롤** (`BookingGrid`)
  - 15번 UserControl은 버튼, 라벨 같은 컨트롤을 모아 붙인 것이었어요.
  - 이번 컨트롤은 자식 컨트롤이 하나도 없고, 전부 `OnPaint`에서 그려요.
- **마우스 좌표 ↔ 칸 번호 계산**: 어느 칸을 눌렀는지 알아내기
- **마우스로 끌기**: `OnMouseDown` → `OnMouseMove` → `OnMouseUp`
- **값을 같이 보내는 이벤트**: `EventHandler<BookingRequestEventArgs>`
- **깜빡임 없이 그리기**: `DoubleBuffered`
- **표와 목록의 선택을 서로 맞추기**
- **입력하는 동안 바로 검사하기**: 저장 버튼을 켜고 끄기

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [BookingGrid.cs](BookingGrid.cs) | **직접 그린 시간표 컨트롤** (그리기, 마우스, 이벤트). 디자이너 파일 없음 |
| [RoomBookingForm.cs](RoomBookingForm.cs) | 메인 화면 (주 넘기기, 요일, 목록, 수정·삭제, 저장) |
| [RoomBookingForm.Designer.cs](RoomBookingForm.Designer.cs) | 메인 화면 배치. `grid = new BookingGrid();`처럼 내 컨트롤도 여기 들어가요 |
| [BookingDialog.cs](BookingDialog.cs) | 예약 만들기·고치기 창 (입력할 때마다 검사) |
| [RoomModels.cs](RoomModels.cs) | 예약 데이터 + 규칙(운영 시간, 겹침 검사) + 저장 (화면 코드 없음) |

- 저장 위치: `%AppData%\WinFormsStudy\room-bookings.json`
- 처음 실행하면 이번 주에 예시 예약 10건이 들어 있어요.

## 메인 화면

![회의실 예약 메인 화면](../../../images/16-booking.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `btnPrevWeek` | ToolStripButton | 이전 주 (그 주 월요일로) | [RoomBookingForm.cs:98](RoomBookingForm.cs#L98) |
| 2 | `btnThisWeek` | ToolStripButton | 이번 주, 오늘 요일로 | [RoomBookingForm.cs:100](RoomBookingForm.cs#L100) |
| 3 | `btnNextWeek` | ToolStripButton | 다음 주 | [RoomBookingForm.cs:99](RoomBookingForm.cs#L99) |
| 4 | `lblWeek` | ToolStripLabel | 보고 있는 주 (월~금) | [RoomBookingForm.cs:56](RoomBookingForm.cs#L56) |
| 5 | `btnNew` | ToolStripButton | 새 예약 (고른 날 10:00~11:00으로 시작) | [RoomBookingForm.cs:139](RoomBookingForm.cs#L139) |
| 6 | `rdoWed` | RadioButton | 요일 버튼 5개 중 하나. `Appearance = Button`, 글자는 코드가 씀 (요일 · 날짜 · 예약 수) | [RoomBookingForm.cs:65](RoomBookingForm.cs#L65) |
| 7 | `grid` | **BookingGrid (내가 만든 컨트롤)** | 시간표. 가로 = 회의실, 세로 = 30분 칸. 막대를 누르면 선택, 빈 칸을 끌면 새 예약 | [BookingGrid.cs:108](BookingGrid.cs#L108) |
| 8 | `lstDay` | ListBox | 그날 예약 목록. 고르면 표에서도 선택됨 (반대도) | [RoomBookingForm.cs:115](RoomBookingForm.cs#L115) |
| 9 | `lblDetail` | Label | 고른 예약 내용 | [RoomBookingForm.cs:124](RoomBookingForm.cs#L124) |
| 10 | `btnEdit` | Button | 수정 (막대를 더블클릭해도 됨) | [RoomBookingForm.cs:145](RoomBookingForm.cs#L145) |
| 11 | `btnDelete` | Button | 삭제. **Delete 키**로도 됨 (폼 `KeyPreview = True`) | [RoomBookingForm.cs:184](RoomBookingForm.cs#L184) |
| 12 | `lblStatus` | ToolStripStatusLabel | 방금 한 일 | [RoomBookingForm.cs:193](RoomBookingForm.cs#L193) |
| 13 | `lblWeekCount` | ToolStripStatusLabel | 이번 주 예약 수 | 〃 4번 |

## 빈 칸을 끄는 중

| 겹칠 때 (빨강, 놓으면 예약 창에서 저장이 막혀요) | 안 겹칠 때 (파랑) |
| --- | --- |
| ![겹치게 끄는 중](../../../images/16-booking-drag.png) | ![겹치지 않게 끄는 중](../../../images/16-booking-drag-ok.png) |

끄는 동안 `_drag`에 (회의실 번호, 시작 칸, 지금 칸)을 기억해 두고, 마우스가 움직일 때마다 `Invalidate()`로 다시 그려요. 선택 상자 색은 그리는 순간 겹침을 검사해서 정해요. → [BookingGrid.cs:168](BookingGrid.cs#L168)

## 예약 창

![새 예약 창](../../../images/16-dialog.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `txtTitle` | TextBox | 회의 제목 | — |
| 2 | `cboOwner` | ComboBox | 예약자. 전에 예약한 사람 이름이 자동완성 | [RoomBookingForm.cs:154](RoomBookingForm.cs#L154) |
| 3 | `cboRoom` | ComboBox | 회의실 (`DropDownList`) | — |
| 4 | `dtpDate` | DateTimePicker | 날짜 | — |
| 5 | `cboStart` | ComboBox | 시작 시각 (09:00~17:30) | [BookingDialog.cs:25](BookingDialog.cs#L25) |
| 6 | `cboEnd` | ComboBox | 끝 시각 (09:30~18:00) | 〃 |
| 7 | `lblCheck` | Label | 검사 결과. 1~6번 중 하나라도 바뀌면 바로 다시 검사 | [BookingDialog.cs:52](BookingDialog.cs#L52) |
| 8 | `btnOk` | Button | 저장. 검사에 걸리면 꺼짐 | [BookingDialog.cs:59](BookingDialog.cs#L59) |
| 9 | `btnCancel` | Button | 취소 | — |

1~6번 컨트롤이 모두 이벤트 하나 `Input_Changed`를 같이 써요. 디자이너 파일에서 `+= Input_Changed;`가 6번 나오는 걸 찾아보세요.

### 겹칠 때

![겹치는 예약](../../../images/16-dialog-conflict.png)

`스탠드업`(소회의실 A, 10:00~10:30)을 수정하는 중이에요. 끝 시간을 11:30으로 늘리고(3번), 회의실을 대회의실로(1번), 날짜를 월요일로(2번) 바꿨더니 월요일 `주간 회의`와 겹친다고 나와요(4번). 저장 버튼도 꺼졌어요(5번).

## 기능 흐름 따라가기

**빈 칸을 끌어서 예약하기**

1. `OnMouseDown`
   - 누른 곳이 예약 막대면 그 예약을 선택하고 끝나요.
   - 빈 칸이면 `HitSlot`으로 몇 번째 회의실, 몇 번째 칸인지 계산해서 `_drag`에 기억해요. ([BookingGrid.cs:95](BookingGrid.cs#L95))
2. `OnMouseMove`: 마우스의 Y 좌표로 지금 칸 번호를 다시 계산하고, 바뀌었으면 다시 그려요. ([BookingGrid.cs:229](BookingGrid.cs#L229))
3. `OnMouseUp`: `BookingRequested` 이벤트를 보내요. 이때 회의실, 시작, 끝을 `BookingRequestEventArgs`에 담아서 같이 보내요. ([BookingGrid.cs:242](BookingGrid.cs#L242))
4. 폼의 `grid_BookingRequested`가 그 값으로 예약 창을 열어요. ([RoomBookingForm.cs:136](RoomBookingForm.cs#L136))
5. 저장하면 JSON에 쓰고, 그 예약이 있는 주·요일로 이동해서 선택해 둬요. ([RoomBookingForm.cs:193](RoomBookingForm.cs#L193))

**좌표 ↔ 칸 계산** (이 프로젝트의 핵심)

```
칸 높이 = (컨트롤 높이 − 위 머리글 34) ÷ 18칸
몇 번째 칸 = (마우스 Y − 34) ÷ 칸 높이        ← 마우스 → 칸 (HitSlot)
칸의 Y 위치 = 34 + 칸 번호 × 칸 높이         ← 칸 → 화면 (SlotRect)
```

창 크기를 바꾸면 칸 높이가 달라지는데, 그릴 때마다 다시 계산하니까 자동으로 맞춰져요. 이건 `ResizeRedraw = true` 덕분이에요.

**표 ↔ 목록 선택 맞추기** ([RoomBookingForm.cs:104](RoomBookingForm.cs#L104))

표에서 고르면 목록을 바꾸고, 목록에서 고르면 표를 바꿔요. 그런데 목록을 바꾸면 목록 이벤트가 다시 와서 표를 바꾸고, 그러면 또 표 이벤트가 와요. 이렇게 끝없이 돌지 않게 `_syncing` 표시를 켜 두고, 그동안 온 이벤트는 무시해요.

**겹침 검사 한 줄** ([RoomModels.cs:47](RoomModels.cs#L47))

```cs
o.Room == b.Room && o.Start < b.End && b.Start < o.End
```

"내가 끝나기 전에 상대가 시작하고, 상대가 끝나기 전에 내가 시작하면" 겹쳐요. 그래서 10:00~11:00 다음에 11:00~12:00을 잡는 건 괜찮아요. 수정할 때는 자기 자신과 겹치지 않게 `o.Id != b.Id`로 빼요.

> 만들면서 겪은 것: `{day:M/d}`로 쓰면 "12/9"가 아니라 **"12-9"**가 나왔어요. 날짜 서식의 `/`는 "그 나라 날짜 구분 기호"라는 뜻이라서 컴퓨터 설정에 따라 바뀌어요. 글자 그대로 `/`를 쓰려면 `{day:M'/'d}`처럼 따옴표로 감싸요. ([RoomBookingForm.cs:71](RoomBookingForm.cs#L71))

## 직접 해 보기

- 예약 막대를 끌어서 다른 시간·회의실로 옮기기 (`OnMouseDown`에서 막대를 잡으면 `_moving`에 기억 → `OnMouseUp`에서 `Validate` 후 저장)
- 막대 아래쪽 끝을 끌어서 길이 늘리기 (마우스가 막대 아래 5px 안이면 `Cursors.SizeNS`)
- 회의실을 하나 더 추가해 보기 (`Rooms` 배열과 `RoomColors`에 한 줄씩. 화면이 알아서 5칸으로 나뉘는지 확인)
- 내 이름으로 예약한 것만 진하게 보이기 (`BookingGrid`에 `Highlight` 속성 추가)
- 시간표 위에 마우스를 올리면 `ToolTip`으로 예약 내용 보여 주기
