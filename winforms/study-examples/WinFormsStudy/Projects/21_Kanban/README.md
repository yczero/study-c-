# 21 칸반 보드 (미니 프로젝트)

[← 예제 모음으로](../../../README.md)

할 일을 카드로 만들고 **할 일 → 하는 중 → 완료** 칸으로 끌어서 옮기는 프로그램이에요. 카드마다 중요도, 마감일, 태그, 체크리스트를 달 수 있어요. 검색과 태그로 거르고, 지운 카드를 되돌리고, 보드 전체를 마크다운으로 내보낼 수 있어요. 바꿀 때마다 자동으로 저장돼요.

**새로 나오는 것**
- **UserControl로 카드 만들기**: 카드 한 장 = `CardView`. 여러 컨트롤을 묶어 하나의 부품처럼 써요.
- **안쪽 컨트롤의 마우스를 카드로 넘겨주기**: 카드 위 글자(Label)를 눌러도 카드를 누른 것처럼
- **드래그 앤 드롭**: `DoDragDrop`, `AllowDrop`, `DragOver`, `DragDrop`, 놓을 자리에 파란 줄 보여 주기
- **ContextMenuStrip**: 우클릭 메뉴와 하위 메뉴(옮기기 ▶), 메뉴를 열기 직전에 항목 바꾸기(`Opening`)
- **CheckedListBox**: 체크리스트, 체크 상태를 유지하며 위아래 옮기기
- **ProgressBar**: 카드의 체크리스트 진행, 상태 표시줄의 완료 비율(`ToolStripProgressBar`)
- **ProcessCmdKey**: 포커스가 어디 있든 받는 단축키
- **지우기 되돌리기**: 지운 카드와 원래 위치를 기억해 두기, 링크처럼 보이는 상태 표시줄 글자(`IsLink`)
- **BeginInvoke**: 이벤트 처리가 다 끝난 뒤로 일을 미루기
- `JsonStringEnumConverter`(enum을 글자로 저장), 처음 실행할 때 예시 데이터

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [KanbanForm.cs](KanbanForm.cs) | 메인 화면 (카드 만들기 · 끌어 옮기기 · 거르기 · 우클릭 메뉴 · 단축키 · 되돌리기 · 내보내기) |
| [KanbanForm.Designer.cs](KanbanForm.Designer.cs) | 도구 막대, 세 칸, 상태 표시줄, 우클릭 메뉴 배치 |
| [CardView.cs](CardView.cs) | 카드 한 장 (UserControl). 내용 채우기, 마우스 넘겨주기, 끌기 시작 알리기, 테두리 |
| [CardView.Designer.cs](CardView.Designer.cs) | 카드 안 배치 |
| [CardEditDialog.cs](CardEditDialog.cs) | 카드 만들기 · 고치기 창 (체크리스트 편집, 제목 검사) |
| [CardEditDialog.Designer.cs](CardEditDialog.Designer.cs) | 창 배치 |
| [KanbanModels.cs](KanbanModels.cs) | 카드 · 보드 · 거르기 · 저장 · 내보내기 (화면 코드 없음) |

- 저장 위치: `%AppData%\WinFormsStudy\kanban.json` (처음 실행하면 예시 카드 7장)
- 단축키: **Ctrl+N** 새 카드 · **Enter** 수정 · **Delete** 삭제 · **Ctrl+Z** 되돌리기 · **Ctrl+D** 복제 · **Ctrl+← →** 옆 칸으로 · **Ctrl+F** 검색 · **Esc** 검색 지우기

## 따라 해 보기 (처음 켰을 때 이 순서로 눌러 보세요)

1. 메뉴에서 **21**을 누르면 예시 카드 7장이 있는 보드가 떠요. (할 일 3 · 하는 중 2 · 완료 2)
2. **"드래그 앤 드롭 이해하기"** 카드를 한 번 눌러요. 파란 테두리가 생기고, 위의 **수정 · 삭제** 버튼이 켜져요.
3. **"운동 30분"** 카드를 마우스로 끌어서 **하는 중** 칸으로 가져가요. 놓을 자리에 파란 줄이 따라다녀요. 놓으면 칸 제목의 숫자가 바뀌어요.
4. 카드 위에서 **오른쪽 클릭** → **옮기기 ▶**. 지금 있는 칸에는 체크가 있고 눌리지 않아요.
5. 검색 칸에 **공부**를 쳐요. 칸 제목이 "보이는 수 / 전체 수"로 바뀌어요.
6. 카드 하나를 고르고 **Delete** → 오른쪽 아래 **↶ 되돌리기** 링크(또는 Ctrl+Z)로 원래 자리에 돌아와요.
7. 카드를 **두 번 누르면** 수정 창이 떠요. 제목을 지우고 **저장**을 누르면 빨간 느낌표가 뜨고 창이 안 닫혀요.
8. 창을 닫았다가 다시 열면 그대로예요. 바꿀 때마다 `kanban.json`에 저장되기 때문이에요.

> 아래 그림은 모두 **실제로 실행해서 찍은 화면**이에요. 빨간 번호는 표의 번호와 같아요.

## 메인 화면

![칸반 보드 메인 화면](../../../images/21-kanban.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `btnNew` | ToolStripButton | 할 일 칸에 새 카드 (Ctrl+N). 칸의 빈 곳을 두 번 눌러도 돼요 | [KanbanForm.cs:263](KanbanForm.cs#L263) |
| 2 | `btnEdit`, `btnDelete` | ToolStripButton | 고른 카드 수정 · 삭제. 고른 카드가 없으면 꺼짐 | [KanbanForm.cs:275](KanbanForm.cs#L275) |
| 3 | `txtSearch` | ToolStripTextBox | 글자를 칠 때마다 제목 · 메모 · 태그 · 체크리스트에서 찾기 | [KanbanForm.cs:361](KanbanForm.cs#L361) |
| 4 | `cboTag` | ToolStripComboBox | 태그로 거르기. 목록은 카드에 있는 태그로 자동으로 채워요 | [KanbanForm.cs:381](KanbanForm.cs#L381) |
| 5 | `btnOverdue` | ToolStripButton | `CheckOnClick = True`. 눌려 있으면 마감 지난 카드만 | [KanbanForm.cs:374](KanbanForm.cs#L374) |
| 6 | `btnExport` | ToolStripButton | 보드를 마크다운 체크박스 목록으로 저장 | [KanbanForm.cs:397](KanbanForm.cs#L397) |
| 7 | `lblTodoHeader` | Label | 칸 제목과 카드 수. 거르는 중이면 "보이는 수 / 전체 수" | [KanbanForm.cs:98](KanbanForm.cs#L98) |
| 8 | `CardView` | UserControl (코드로 만듦) | 카드 한 장. 고른 카드는 파란 테두리. 아래 [카드 한 장](#카드-한-장-cardview) 참고 | [KanbanForm.cs:70](KanbanForm.cs#L70) |
| 9 | `flpDone` | FlowLayoutPanel | 카드를 위에서 아래로 쌓는 칸. `AllowDrop = True`라서 카드를 놓을 수 있어요 | [KanbanForm.cs:210](KanbanForm.cs#L210) |
| 10 | `lblSummary` | ToolStripStatusLabel | 전체 · 완료 · 마감 지난 카드 수 | [KanbanForm.cs:114](KanbanForm.cs#L114) |
| 11 | `prgDone`, `lblPercent` | ToolStripProgressBar | 완료 비율 | [KanbanForm.cs:114](KanbanForm.cs#L114) |
| 12 | `lblStatus` | ToolStripStatusLabel | 방금 한 일 | [KanbanForm.cs:138](KanbanForm.cs#L138) |


## 카드 한 장 (`CardView`)

![카드 한 장](../../../images/21-card.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `pnlPriority` | Panel (`Dock = Left`) | 중요도 색 띠. 높음 빨강 · 보통 주황 · 낮음 회색 | [CardView.cs:81](CardView.cs#L81) |
| 2 | `lblTitle` | Label (`AutoEllipsis`) | 제목. 길면 "…". 완료면 회색 + 가운데 줄 | [CardView.cs:83](CardView.cs#L83) |
| 3 | `lblInfo` | Label | 마감일과 남은 날. 지났으면 빨강, 2일 안이면 주황 | [CardView.cs:99](CardView.cs#L99) |
| 4 | `flpTags` | FlowLayoutPanel | 태그 칩(Label)을 코드로 만들어 넣어요. 같은 태그는 늘 같은 색 | [CardView.cs:108](CardView.cs#L108) |
| 5 | `prgCheck` | ProgressBar | 체크리스트 진행. 체크리스트가 없으면 숨김 | [CardView.cs:130](CardView.cs#L130) |
| 6 | `lblCheck` | Label | 끝낸 수 / 전체 수 | [CardView.cs:131](CardView.cs#L131) |

**카드 위의 글자를 눌러도 카드가 눌리게** ([CardView.cs:138](CardView.cs#L138))

UserControl 안의 Label을 누르면 마우스 이벤트는 카드가 아니라 **그 Label**에 와요. 그러면 글자 위를 누르면 카드가 안 골라지고, 끌리지도 않아요. 그래서 카드를 만들 때 안쪽 컨트롤 모두의 `MouseDown` · `MouseMove` · `MouseUp` · `DoubleClick`에 연결해 두고, 좌표를 카드 기준으로 바꿔서(`ToCard`) 카드의 `OnMouseDown`을 대신 불러 줘요. 태그 칩은 나중에 만들어지니까 만들 때마다 따로 연결해요.

우클릭 메뉴는 이렇게 안 해도 돼요. 메뉴를 띄우는 메시지(WM_CONTEXTMENU)는 Label이 처리하지 않으면 저절로 부모(카드)로 올라가서, 카드의 `ContextMenuStrip`이 떠요.

## 끌어서 옮기기

![카드를 끄는 중](../../../images/21-kanban-drag.png)

"운동 30분" 카드를 **하는 중** 칸의 두 카드 사이로 끌고 있는 모습이에요.

| 번호 | 무엇 | 설명 | 코드 |
| --- | --- | --- | --- |
| 1 | 끄는 카드 (`_dragCard`) | 놓기 전까지는 원래 자리(할 일 칸)에 그대로 있어요. 마우스를 놓아야 옮겨져요 | [KanbanForm.cs:188](KanbanForm.cs#L188) |
| 2 | 놓을 자리 (`_dropMarker`) | 높이 4px짜리 파란 Panel 하나를 칸 안의 그 자리로 옮겨 끼워요. 카드 사이에 줄이 생긴 것처럼 보여요 | [KanbanForm.cs:238](KanbanForm.cs#L238) |
| 3 | `flpDoing` | 마우스가 위에 있는 칸. 마우스가 움직일 때마다 `DragOver`가 불리고, `e.Effect = Move`라서 커서에 작은 네모(옮기기 표시)가 붙어요 | [KanbanForm.cs:197](KanbanForm.cs#L197) |

> 화면 캡처에는 마우스 커서가 찍히지 않아요. 이 그림은 `DragOver`가 하는 일(파란 줄 끼우기)을 그대로 불러 놓고 찍었어요. 놓은 뒤에는 "하는 중" 칸이 **드래그 앤 드롭 이해하기 → 운동 30분 → 장보기** 순서가 되는 것까지 확인했어요.

```
카드에서 마우스 누름 → 조금 움직임 (SystemInformation.DragSize보다 많이)
  → CardView가 DragRequested 이벤트
  → 폼이 card.DoDragDrop(...)     ← 마우스를 놓을 때까지 이 줄에서 기다림
       끄는 동안: 칸의 DragOver   → e.Effect = Move, 파란 줄 옮기기
       놓으면:   칸의 DragDrop   → 마우스 아래 카드 "앞"에 넣기 (KanbanBoard.Move)
  → DoDragDrop이 끝남 → 파란 줄 치우기
```

- **어디에 놓을지** ([KanbanForm.cs:227](KanbanForm.cs#L227)): 마우스 좌표(화면 기준 `e.X`, `e.Y`)를 칸 기준으로 바꾸고, 위에서부터 카드를 보면서 "마우스가 카드의 위쪽 절반에 있으면 그 카드 앞". 끝까지 없으면 맨 뒤.
- **카드 위에 놓아도 되는 이유**: 카드는 `AllowDrop`이 꺼져 있는데, 놓을 곳을 찾을 때 윈도우가 마우스 아래 컨트롤부터 부모 쪽으로 올라가면서 받아 주는 곳(칸)을 찾아요.
- **넣기** ([KanbanModels.cs:94](KanbanModels.cs#L94)): 카드는 한 목록(`Items`)에 세 칸이 섞여 있고, 같은 칸 안의 순서는 목록 안의 순서예요. 그래서 "어느 칸, 몇 번째"가 아니라 "어느 칸, 어느 카드 앞"으로 넣어요. 검색으로 일부 카드가 숨어 있어도 순서가 꼬이지 않아요.
- **다시 그리기를 미루는 이유** ([KanbanForm.cs:138](KanbanForm.cs#L138)): `DragDrop`은 아직 `DoDragDrop` 안에서 불려요. 여기서 카드를 다 지우고 새로 만들면, 끌기를 진행하던 카드가 사라져요. 그래서 `BeginInvoke`로 지금 하던 일이 다 끝난 다음에 다시 그려요. 카드를 두 번 눌러 고칠 때도 같은 이유로 미뤄요.

## 우클릭 메뉴 (`cmsCard`)

![우클릭 메뉴](../../../images/21-kanban-menu.png)

| 번호 | 이름 | 하는 일 | 코드 |
| --- | --- | --- | --- |
| 1 | `mnuEdit` | 수정. 굵은 글씨 = 두 번 클릭과 같은 기본 동작 | [KanbanForm.cs:275](KanbanForm.cs#L275) |
| 2 | `mnuDuplicate` | 바로 아래에 복사본. 체크리스트는 새로 복사 | [KanbanForm.cs:307](KanbanForm.cs#L307) |
| 3 | `mnuMoveTo` | 하위 메뉴. `DropDownItems`에 세 칸 | [KanbanForm.Designer.cs:362](KanbanForm.Designer.cs#L362) |
| 4 | `mnuDelete` | 삭제 → 상태 표시줄에 되돌리기 링크 | [KanbanForm.cs:285](KanbanForm.cs#L285) |
| 5 | `mnuMoveTodo` | 지금 있는 칸은 체크 표시 + 꺼짐 | [KanbanForm.cs:336](KanbanForm.cs#L336) |

메뉴 오른쪽의 "Enter", "Ctrl+D"는 `ShortcutKeyDisplayString`으로 글자만 써 둔 거예요. 진짜 단축키는 `ProcessCmdKey`가 처리해요. ([KanbanForm.cs:416](KanbanForm.cs#L416))

## 검색과 되돌리기

![공부로 검색하고 카드를 하나 지운 화면](../../../images/21-kanban-filter.png)

| 번호 | 이름 | 설명 | 코드 |
| --- | --- | --- | --- |
| 1 | `txtSearch` | "공부"를 치면 그 글자가 들어간 카드만 보여요 | [KanbanModels.cs:150](KanbanModels.cs#L150) |
| 2 | `lblTodoHeader` | "할 일 · 1 / 1": 할 일 칸에 "공부"가 들어간 카드가 1장 보이고, 전체도 1장 (1장은 지웠으니까) | [KanbanForm.cs:98](KanbanForm.cs#L98) |
| 3 | `lblDoingHeader` | "하는 중 · 1 / 3": 3장 중 1장만 보여요 | [KanbanForm.cs:98](KanbanForm.cs#L98) |
| 4 | `lblUndo` | `IsLink = True`라서 링크처럼 보여요. 누르거나 Ctrl+Z → 지운 자리에 되돌리기 | [KanbanForm.cs:296](KanbanForm.cs#L296) |

지울 때 카드와 **원래 목록 위치**를 함께 기억해 둬요(`_lastDeleted`). 되돌리면 그 자리에 다시 넣어서 칸 안 순서도 그대로예요.

## 카드 수정 창 (`CardEditDialog`)

![카드 수정 창](../../../images/21-edit-dialog.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `txtTitle` | TextBox | 제목. 비어 있으면 `errorProvider1`이 빨간 느낌표 | [CardEditDialog.cs:97](CardEditDialog.cs#L97) |
| 2 | `txtNote` | TextBox (`Multiline`) | 메모. 있으면 카드에 "메모" 표시 | — |
| 3 | `cboPriority` | ComboBox | 낮음 · 보통 · 높음. 순서 = enum 순서라서 `SelectedIndex`를 그대로 바꿔 씀 | [CardEditDialog.cs:107](CardEditDialog.cs#L107) |
| 4 | `cboStatus` | ComboBox | 칸. 바로 안 바꾸고 `ChosenStatus`로 알려 주면 폼이 옮겨요 (완료 날짜 기록 때문) | [CardEditDialog.cs:28](CardEditDialog.cs#L28) |
| 5 | `chkDue`, `dtpDue` | CheckBox, DateTimePicker | 체크해야 마감일이 생겨요 (`DateTime?`) | [CardEditDialog.cs:30](CardEditDialog.cs#L30) |
| 6 | `txtTags` | TextBox (`PlaceholderText`) | 쉼표로 나눠서 태그. 앞의 #, 빈칸, 같은 태그는 정리 | [CardEditDialog.cs:113](CardEditDialog.cs#L113) |
| 7 | `clbChecklist` | CheckedListBox (`CheckOnClick`) | 체크리스트. 한 번 눌러 바로 체크 | — |
| 8 | `btnUp`, `btnDown`, `btnRemoveItem` | Button | 위아래 옮기기(체크 상태도 같이) · 삭제 | [CardEditDialog.cs:68](CardEditDialog.cs#L68) |
| 9 | `txtNewItem`, `btnAddItem` | TextBox, Button | 적고 Enter 또는 추가 | [CardEditDialog.cs:35](CardEditDialog.cs#L35) |
| 10 | `btnOk` | Button | 검사 → 카드에 반영 → `DialogResult = OK` | [CardEditDialog.cs:93](CardEditDialog.cs#L93) |
| 11 | `btnCancel` | Button | `CancelButton`이라 Esc로도 닫혀요. 카드는 그대로 | — |

### 제목을 비우고 저장하면

![제목이 비어 있을 때](../../../images/21-edit-error.png)

| 번호 | 이름 | 설명 | 코드 |
| --- | --- | --- | --- |
| 1 | `txtTitle` + `errorProvider1` | 오른쪽에 빨간 ⊗가 생기고, 마우스를 올리면 "제목을 적어 주세요."가 보여요. `return`으로 빠져나가서 카드도 안 바뀌고 창도 안 닫혀요 | [CardEditDialog.cs:97](CardEditDialog.cs#L97) |

`MessageBox`로 막는 것보다 덜 귀찮아요. 어디가 틀렸는지 그 칸 옆에 바로 보이니까요. 제목을 다시 적으면 `SetError(txtTitle, "")`로 지워요.

> 알아 두기: 이 창은 `AcceptButton`을 일부러 안 정했어요. 정하면 체크리스트 입력 칸에서 Enter를 칠 때 항목이 추가되는 대신 "저장"이 눌려서 창이 닫혀 버려요.

## 기능 흐름 따라가기

**보드 다시 그리기** ([KanbanForm.cs:70](KanbanForm.cs#L70))

1. 칸마다 전 카드를 `Controls.Clear()` 하고 `Dispose()`
2. 그 칸의 카드 중 검색 · 태그 · 마감 조건에 맞는 것만 `CardView`로 만들어서 넣기
3. 이벤트 연결: 누름 → 고르기, 두 번 클릭 → 수정, 끌기 요청 → 드래그 시작
4. 칸 제목의 수, 상태 표시줄의 합계 · 비율 바꾸기

보드를 바꾸는 모든 일(만들기, 고치기, 옮기기, 지우기, 되돌리기, 복제)은 마지막에 `SaveAndRefresh`를 불러요. JSON 저장 → 태그 목록 → 다시 그리기가 한 곳에 모여 있어서 빠뜨릴 일이 없어요.

**단축키** ([KanbanForm.cs:416](KanbanForm.cs#L416))

`KeyDown` 대신 `ProcessCmdKey`를 덮어써요. 이 메서드는 포커스가 어느 컨트롤에 있든 **폼이 먼저** 키를 받아요. `true`를 돌려주면 그 키는 컨트롤로 가지 않아요. 단, 검색 칸에 글자를 치는 중이면 Delete나 Enter는 검색 칸에 넘겨요.

**완료 날짜** ([KanbanModels.cs:134](KanbanModels.cs#L134))

완료 칸에 들어가는 순간 `Completed`에 지금 시각을 적고, 다른 칸으로 나가면 지워요. 카드를 옮기는 길(끌기, 메뉴, Ctrl+→, 수정 창)이 여러 개라서, 이 규칙은 폼이 아니라 `KanbanBoard.Move` 한 곳에만 있어요.

**마크다운 내보내기** ([KanbanModels.cs:218](KanbanModels.cs#L218))

```markdown
## 하는 중

- [ ] **드래그 앤 드롭 이해하기** (높음, 마감 12/15, 체크 2/3) #공부
```

깃허브 README나 이슈에 붙여 넣으면 체크박스 목록으로 보여요.

## 확인한 것

이 README의 그림을 찍으면서 프로그램으로 아래 12가지를 확인했어요. (모두 통과)

- 처음 실행하면 예시 카드 7장, 칸마다 3 · 2 · 2장
- 고른 카드가 없으면 수정 · 삭제 버튼이 꺼지고, 고르면 켜지고 파란 테두리
- 끄는 동안 파란 줄이 마우스 아래 카드 **앞**에 끼워짐 → 놓으면 그 자리로 옮겨지고 파일에 저장
- 우클릭 메뉴에서 지금 칸은 체크 + 꺼짐, 다른 칸은 켜짐
- "공부" 검색 → 칸 제목이 "보이는 수 / 전체 수"
- 지우기 → 되돌리기 링크가 보임 → 되돌리면 7장, **원래 순서 자리**로
- 수정 창에서 제목을 비우고 저장 → 오류 표시, 카드 제목은 그대로

## 직접 해 보기

- 칸 추가하기 ("보류" 칸). `CardStatus`에 하나 더, `tlpBoard` 열 하나 더, 딕셔너리 두 개에 한 줄씩
- 칸마다 최대 카드 수 정하기 (하는 중은 3장까지. 넘으면 놓을 수 없게 `e.Effect = None`)
- 카드를 끄는 동안 반투명한 카드 그림이 마우스를 따라다니게 하기
- 마감일이 오늘인 카드가 있으면 프로그램을 켤 때 알려 주기 (14번 일정 관리의 알림 참고)
- 지우기를 한 번만이 아니라 여러 번 되돌리기 (`Stack<(KanbanItem, int)>`)
- 보드 여러 개 (파일 메뉴에서 보드 열기 · 새 보드)
