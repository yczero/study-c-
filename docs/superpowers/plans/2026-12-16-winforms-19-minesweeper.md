# WinForms 19 지뢰찾기 + 메뉴 정리 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 지워진 17·18번 때문에 깨진 빌드를 고치고, 미니 프로젝트 19 지뢰찾기를 기존 형식대로 추가한다.

**Architecture:** 게임 규칙은 화면 없는 `MineBoard` 클래스(MineModels.cs), 화면은 `MinesweeperForm`(디자이너 파일 + 코드)이 맡는다. 칸은 `Button`을 코드로 만들어 `TableLayoutPanel` 없이 `pnlBoard`에 직접 놓고, 모든 칸이 마우스 이벤트 하나를 같이 쓴다.

**Tech Stack:** .NET 10 WinForms (`net10.0-windows`), C# 12+, 추가 패키지 없음.

**Spec:** `docs/superpowers/specs/2026-12-16-winforms-mini-projects-design.md`

## Global Constraints

- 네임스페이스 `WinFormsStudy.Projects`, 폴더 `WinFormsStudy/Projects/19_Minesweeper/`
- 폰트 `맑은 고딕` 10F, 코드 주석·화면 글자는 한국어 (기존 프로젝트 말투: "~해요")
- 이 환경에는 .NET SDK가 없다 → 테스트 프로젝트·자동 빌드 없음. 확인은 사용자가 Visual Studio에서 F5.
- 기록(최고 기록) 저장: `%AppData%\WinFormsStudy\minesweeper-best.json`

## Review Focus

1. 첫 클릭이 지뢰인 경우 → 첫 클릭 칸과 주변 8칸에는 지뢰를 두지 않는다 (판을 첫 클릭 뒤에 만든다).
2. 빈칸 이어 열기가 큰 판(16×30)에서 → 재귀 대신 `Queue`로 열어 스택 넘침 없이.
3. 깃발 꽂은 칸을 왼쪽 클릭 → 아무 일도 없어야 한다.
4. 게임 끝난 뒤 클릭 → 무시, 타이머 멈춤.
5. 난이도 바꿀 때 버튼 480개 다시 만들기 → `SuspendLayout`/`ResumeLayout`, 이전 버튼 `Dispose`.

---

### Task 1: 예제 메뉴와 README 정리

**Files:**
- Modify: `winforms/study-examples/WinFormsStudy/Form1.cs` (17·18 줄 삭제, 19 줄 추가)
- Modify: `winforms/study-examples/README.md` (트리, 공부 순서, 미니 프로젝트 표에서 17·18 → 19)
- Modify: `winforms/README.md` (없는 weather-app·budget-app 링크 삭제)

- [ ] `grep -rn "ChatServerForm\|ProductionDashboardForm\|17_Messenger\|18_Production\|weather-app\|budget-app" winforms` → 남은 것 없음
- [ ] Commit

### Task 2: MineBoard (규칙)

**Files:** Create `Projects/19_Minesweeper/MineModels.cs`

**Interfaces (Produces):**
- `record Difficulty(string Name, int Rows, int Cols, int Mines)`; `static Difficulty[] All` = 초급 9×9/10, 중급 16×16/40, 고급 16×30/99
- `enum CellState { Hidden, Flagged, Question, Open }`
- `class MineBoard(int rows, int cols, int mines, Random? random = null)`
  - `int Rows, Cols, MineCount; bool IsMine(int r,int c); int Adjacent(int r,int c); CellState State(int r,int c)`
  - `List<(int R,int C)> Open(int r,int c)` — 바뀐 칸 목록 반환. 첫 Open에서 지뢰 배치(첫 칸+주변 제외). 0이면 Queue로 이어 열기. Flagged면 빈 목록.
  - `List<(int R,int C)> Chord(int r,int c)` — 열린 숫자 칸에서 주변 깃발 수 == 숫자면 나머지 열기
  - `void ToggleMark(int r,int c)` — Hidden → Flagged → Question → Hidden
  - `bool IsLost, IsWon; int FlagCount`
- `static class MineRecords { Dictionary<string,int> Load(string file); void Save(string file, Dictionary<string,int>) }`

- [ ] 코드 읽기 검토: Review Focus 1·2·3·4가 코드에 있는지
- [ ] Commit

### Task 3: MinesweeperForm (화면)

**Files:** Create `MinesweeperForm.cs`, `MinesweeperForm.Designer.cs`

- 디자이너: `toolStrip1`(`cboLevel` ToolStripComboBox, `btnNew` 😊 버튼), `pnlTop`(`lblMines` 남은 지뢰, `lblTime` 시간), `pnlBoard`(칸), `statusStrip1`(`lblStatus`, `lblBest`), `timer1`(Interval 1000)
- 코드: `NewGame()`, `BuildButtons()`, `Cell_MouseUp`(Left=Open, Right=ToggleMark, Middle 또는 양쪽=Chord), `Paint cell(Button,int,int)`, `timer1_Tick`, 끝날 때 기록 저장
- 칸 크기 28px, 숫자 색 1 파랑, 2 초록, 3 빨강, 4 남색, 5 갈색, 6 청록, 7 검정, 8 회색
- 폼 크기는 판 크기에 맞춰 `ClientSize` 다시 계산
- [ ] `Form1.cs`에 `("19  ★ 미니 프로젝트 — 지뢰찾기", () => new MinesweeperForm())`
- [ ] Commit

### Task 4: README + 화면 그림

**Files:** Create `Projects/19_Minesweeper/README.md`, `winforms/study-examples/images/19-minesweeper.png`

- 그림: 고급 아닌 초급 판, 진행 중 상태, 번호 이름표 1~N (Python + cairo로 그림)
- 표: 번호 | 이름 | 종류 | 하는 일 | 코드(줄 링크) — 줄 번호는 최종 코드에서 `grep -n`으로
- [ ] 링크된 줄 번호가 실제 줄과 맞는지 확인
- [ ] Commit, push, PR
