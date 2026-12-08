# 12 도서 대여 관리 (미니 프로젝트)

[← 예제 모음으로](../../../README.md)

책 목록을 검색하고, 대여·반납하고, 연체료를 계산하는 업무용 화면이에요. 회사에서 흔히 보는 "목록 조회 + 등록 + 처리" 프로그램과 모양이 같아요.

**새로 나오는 것**: LINQ로 표 거르기, 칸마다 색 바꾸기(`CellFormatting`), `DateTime?`(날짜가 없을 수도 있음), ComboBox 자동완성, 바뀔 때마다 JSON 저장

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [LibraryForm.cs](LibraryForm.cs) | 메인 화면의 이벤트 처리 (검색, 대여, 반납, 등록, 삭제, 색칠) |
| [LibraryForm.Designer.cs](LibraryForm.Designer.cs) | 메인 화면의 컨트롤 배치 |
| [BorrowDialog.cs](BorrowDialog.cs) | 대여할 회원 이름 입력 창 |
| [BookDialog.cs](BookDialog.cs) | 새 책 등록 창 |
| [LibraryModels.cs](LibraryModels.cs) | 책 데이터 + 도서관 규칙(대여 14일, 연체료 하루 100원) + 검색 + 저장 |

저장 위치: `%AppData%\WinFormsStudy\library.json` (처음 실행하면 예시 책 12권으로 시작)

## 메인 화면

![도서 대여 관리 메인 화면](../../../images/12-library.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `txtSearch` | TextBox | 제목·저자 검색. 글자를 칠 때마다 바로 걸러짐 (`TextChanged`) | [LibraryForm.cs:50](LibraryForm.cs#L50) |
| 2 | `cboCategory` | ComboBox | 분류 고르기. 항목은 코드에서 채움 | [LibraryForm.cs:30](LibraryForm.cs#L30) |
| 3 | `chkAvailableOnly` | CheckBox | 대여 가능한 책만 보기 | 〃 1번과 같은 이벤트 |
| 4 | `btnAddBook` | Button | 새 책 등록 (BookDialog) | [LibraryForm.cs:126](LibraryForm.cs#L126) |
| 5 | `dgvBooks` | DataGridView | 책 목록. `BindingSource`에 걸러낸 목록을 넣으면 표가 바뀜 | [LibraryForm.cs:52](LibraryForm.cs#L52) |
| 6 | `colStatus` | 표의 칸 | `DataPropertyName = StatusText` → 계산해서 만든 글자 ("연체 6일") | [LibraryModels.cs:22](LibraryModels.cs#L22) |
| 7 | `colDue` | 표의 칸 | 반납 예정일. `DefaultCellStyle.Format = yyyy-MM-dd` | — |
| 8 | `btnBorrow` | Button | 대여 (빌릴 수 있는 책을 골랐을 때만 켜짐) | [LibraryForm.cs:98](LibraryForm.cs#L98) |
| 9 | `btnReturn` | Button | 반납 + 연체료 계산 | [LibraryForm.cs:111](LibraryForm.cs#L111) |
| 10 | `btnDeleteBook` | Button | 책 삭제 (대여 중이면 꺼짐) | [LibraryForm.cs:137](LibraryForm.cs#L137) |
| 11 | `lblStatus` | ToolStripStatusLabel | 방금 한 일 알림. `Spring = True`라 남는 너비를 다 씀 | [LibraryForm.cs:154](LibraryForm.cs#L154) |
| 12 | `lblCount` | ToolStripStatusLabel | 전체 / 검색 결과 / 대여 중 권수 | [LibraryForm.cs:64](LibraryForm.cs#L64) |
| 13 | `lblOverdue` | ToolStripStatusLabel | 연체 권수 (빨간 글씨) | [LibraryForm.cs:65](LibraryForm.cs#L65) |

**줄 색깔**: 연체는 빨강, 대여 중은 연노랑 → `dgvBooks_CellFormatting`에서 칸을 그리기 직전에 색을 바꿔요. [LibraryForm.cs:82](LibraryForm.cs#L82)

**버튼 켜고 끄기**: 고른 줄이 바뀔 때(`CurrentCellChanged`)마다 그 책 상태를 보고 정해요. [LibraryForm.cs:70](LibraryForm.cs#L70)

## 검색해 보기 (분류 IT + 대여 가능만)

![검색 결과](../../../images/12-library-search.png)

세 조건을 LINQ `Where`로 하나씩 이어 붙여 걸러요. → [LibraryModels.cs:42](LibraryModels.cs#L42)

## 대여 창

![대여 창](../../../images/12-borrow-dialog.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `lblBook` | Label | 빌릴 책 | [BorrowDialog.cs:15](BorrowDialog.cs#L15) |
| 2 | `cboMember` | ComboBox | 회원 이름. 예전에 빌린 사람 이름이 자동완성됨 (`AutoCompleteMode = SuggestAppend`) | [BorrowDialog.cs:17](BorrowDialog.cs#L17) |
| 3 | `lblDueValue` | Label | 반납 예정일 = 오늘 + 14일 | [BorrowDialog.cs:16](BorrowDialog.cs#L16) |
| 4 | `btnOk` | Button | 이름이 비었으면 ErrorProvider 표시, 아니면 OK | [BorrowDialog.cs:22](BorrowDialog.cs#L22) |
| 5 | `btnCancel` | Button | 취소 | — |

## 책 등록 창 (제목 없이 등록을 누른 모습)

![책 등록 창](../../../images/12-book-dialog.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `txtTitle` | TextBox | 제목. 비어 있으면 옆에 빨간 느낌표 (`ErrorProvider`) | [BookDialog.cs:21](BookDialog.cs#L21) |
| 2 | `txtAuthor` | TextBox | 저자 | 〃 |
| 3 | `cboCategory` | ComboBox | 분류 (`DropDownList` = 목록에서만 고름) | [BookDialog.cs:9](BookDialog.cs#L9) |
| 4 | `btnOk` | Button | 검사 통과하면 `DialogResult = OK` | 〃 |

## 기능 흐름 따라가기

**반납 (연체된 책)**

1. 표에서 줄을 고름 → `CurrentCellChanged` → `UpdateButtons()`가 "반납"만 켬
2. "반납" 클릭 → `btnReturn_Click`
3. `LibraryService.OverdueDays(책, 오늘)`로 연체 일수 계산 → 확인 창에 "6일 연체 · 연체료 600원" ([LibraryModels.cs:63](LibraryModels.cs#L63))
4. 예 → `LibraryService.Return(...)`이 대여자·날짜를 지우고 연체료를 돌려줌
5. `SaveAndShow(...)` → JSON 파일 저장 → `ShowBooks()`로 표 다시 그리기 ([LibraryForm.cs:149](LibraryForm.cs#L149))

**새 책 번호 정하기**: 가장 큰 번호 + 1 → [LibraryForm.cs:132](LibraryForm.cs#L132)

## 직접 해 보기

- 대여 기간을 7일로 바꿔 보기 (`LoanDays` 한 곳만 바꾸면 화면 문구까지 다 바뀌는지 확인)
- 표를 더블클릭하면 대여/반납이 되게 하기 (`CellDoubleClick` 이벤트)
- 회원 한 명이 3권 넘게 못 빌리게 막기 (`btnBorrow_Click`에서 검사)
- "연체만 보기" 체크박스 추가 (`Search`에 조건 하나 더)
