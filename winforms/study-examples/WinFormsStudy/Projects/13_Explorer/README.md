# 13 파일 탐색기 (미니 프로젝트)

[← 예제 모음으로](../../../README.md)

왼쪽 폴더 트리, 오른쪽 파일 목록으로 내 컴퓨터를 둘러보는 프로그램이에요. **읽기 전용**이라 지우기·이름 바꾸기 기능은 일부러 넣지 않았어요.

**새로 나오는 것**: `TreeView`(필요할 때 읽어 오기), `ListView`(보기 4가지, 머리글 클릭 정렬), `ImageList`(아이콘 보관), `SplitContainer`(가운데 막대 끌기), `ToolStrip`(도구 막대), `ContextMenuStrip`(우클릭 메뉴), 파일을 연결된 프로그램으로 열기

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [ExplorerForm.cs](ExplorerForm.cs) | 화면 전체의 이벤트 처리 + 정렬 규칙(`FileListSorter`) |
| [ExplorerForm.Designer.cs](ExplorerForm.Designer.cs) | 컨트롤 배치 |

## 메인 화면 (자세히 보기)

![파일 탐색기 메인 화면](../../../images/13-explorer.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `btnBack` | ToolStripButton | 뒤로. 지나온 폴더를 `Stack`에 쌓아 두고 하나씩 꺼냄 | [ExplorerForm.cs:222](ExplorerForm.cs#L222) |
| 2 | `btnUp` | ToolStripButton | 상위 폴더로 | [ExplorerForm.cs:227](ExplorerForm.cs#L227) |
| 3 | `txtPath` | ToolStripTextBox | 주소창. 경로를 치고 Enter | [ExplorerForm.cs:235](ExplorerForm.cs#L235) |
| 4 | `btnGo` | ToolStripButton | 주소창 경로로 이동 | [ExplorerForm.cs:233](ExplorerForm.cs#L233) |
| 5 | `cboView` | ToolStripComboBox | 보기 방식 (자세히 / 큰 아이콘 / 작은 아이콘 / 목록) | [ExplorerForm.cs:245](ExplorerForm.cs#L245) |
| 6 | `btnHidden` | ToolStripButton | 숨김 파일 보이기. `CheckOnClick = True`라 누를 때마다 켜짐/꺼짐 | [ExplorerForm.cs:242](ExplorerForm.cs#L242) |
| 7 | `tvFolders` | TreeView | 폴더 트리. ▶를 누를 때 그 아래 폴더를 읽음 | [ExplorerForm.cs:59](ExplorerForm.cs#L59) |
| 8 | `lvFiles` | ListView | 폴더 내용. 더블클릭하면 폴더는 들어가고 파일은 열림 | [ExplorerForm.cs:85](ExplorerForm.cs#L85) |
| 9 | `chSize` | ColumnHeader | 머리글. 누르면 그 칸으로 정렬 (폴더는 항상 위) | [ExplorerForm.cs:203](ExplorerForm.cs#L203) |
| 10 | `lblStatus` | ToolStripStatusLabel | 항목 개수, 오류 안내 | — |
| 11 | `lblSelection` | ToolStripStatusLabel | 고른 파일 수와 크기 합계 | [ExplorerForm.cs:211](ExplorerForm.cs#L211) |

7번과 8번 사이 세로 막대는 `SplitContainer`예요. 마우스로 끌면 왼쪽/오른쪽 너비가 바뀌어요. (디자이너: `splitContainer1.SplitterDistance = 250`)

## 큰 아이콘 보기 + 우클릭 메뉴

![큰 아이콘 보기와 우클릭 메뉴](../../../images/13-explorer-menu.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `cboView` | ToolStripComboBox | "큰 아이콘" → `lvFiles.View = View.LargeIcon` | [ExplorerForm.cs:245](ExplorerForm.cs#L245) |
| 2 | `lvFiles` | ListView | 큰 아이콘은 `LargeImageList`(32×32), 자세히는 `SmallImageList`(16×16)에서 그림을 가져옴 | [ExplorerForm.cs:141](ExplorerForm.cs#L141) |
| 3 | `mnuOpen` | ToolStripMenuItem | 열기 | [ExplorerForm.cs:180](ExplorerForm.cs#L180) |
| 4 | `mnuCopyPath` | ToolStripMenuItem | 경로를 클립보드로 복사 (`ShortcutKeys` = Ctrl+Shift+C) | [ExplorerForm.cs:267](ExplorerForm.cs#L267) |
| 5 | `mnuShowInExplorer` | ToolStripMenuItem | Windows 탐색기를 열고 그 파일을 선택 | [ExplorerForm.cs:274](ExplorerForm.cs#L274) |

우클릭 메뉴(`cmsFile`)는 `lvFiles.ContextMenuStrip`에 연결돼 있어서 따로 코드 없이 우클릭하면 떠요. 뜨기 직전(`Opening`)에 아무것도 안 골랐으면 메뉴를 꺼요. [ExplorerForm.cs:259](ExplorerForm.cs#L259)

## 기능 흐름 따라가기

**트리를 펼칠 때 (필요할 때 읽어 오기)**

1. 처음에는 드라이브와 "바탕 화면", "문서"만 넣고, 각 노드에 가짜 자식 "…"을 하나 넣어 ▶가 보이게 함 ([ExplorerForm.cs:51](ExplorerForm.cs#L51))
2. ▶를 누르면 `BeforeExpand` → 가짜 자식을 지우고 진짜 하위 폴더를 읽어 넣음
3. 한 번 읽은 폴더는 다시 안 읽음 → C 드라이브 전체를 처음부터 읽지 않아서 빠름

**폴더를 열 때 (`Navigate`)**

1. 폴더가 있는지 확인 → 읽기 (권한 없는 폴더는 `UnauthorizedAccessException`을 잡아서 상태줄에 안내)
2. 지금 폴더를 뒤로 가기 `Stack`에 넣음
3. `BeginUpdate()` → 항목을 다 넣고 → `Sort()` → `EndUpdate()` (넣는 동안 화면 갱신을 멈춰서 깜빡임이 없음)
4. 파일 아이콘은 확장자마다 한 번만 꺼내서 `ImageList`에 보관 ([ExplorerForm.cs:141](ExplorerForm.cs#L141))

> 만들면서 겪은 버그: 아이콘을 `ImageList`에 넣은 뒤 바로 `Dispose`했더니 목록이 텅 비고 화면이 20초 넘게 멈췄어요. `ImageList`는 화면에 처음 그릴 때까지 원본 아이콘을 들고 있다가 변환하기 때문이에요. 그래서 그 줄에는 `using`이 없어요.

## 직접 해 보기

- 트리에 "다운로드" 폴더 추가하기 (`BuildTree`, 경로: `Path.Combine(사용자 폴더, "Downloads")`)
- 주소창 옆에 파일 이름 검색 칸 만들기 (`lvFiles` 항목 중 이름에 글자가 들어간 것만 남기기)
- 이미지 파일을 고르면 오른쪽 아래에 `PictureBox`로 미리보기 띄우기
- 트리에서 폴더를 고르면 오른쪽 목록도 그 폴더로, 오른쪽에서 폴더에 들어가면 트리도 펼쳐지게 맞추기
