# 19 지뢰찾기 (미니 프로젝트)

[← 예제 모음으로](../../../README.md)

윈도우에 들어 있던 그 지뢰찾기예요. 칸을 열다가 지뢰를 밟으면 지고, 지뢰가 아닌 칸을 모두 열면 이겨요. 숫자는 **주변 8칸에 있는 지뢰 수**예요. 지뢰라고 생각되는 칸에는 오른쪽 클릭으로 깃발을 꽂아요.

**새로 나오는 것**
- **버튼 수백 개를 코드로 만들고 지우기** (초급 81개, 고급 480개)
  - 11번 키오스크에서는 메뉴 버튼 몇 개를 만들었어요. 이번에는 난이도를 바꿀 때마다 전부 지우고 새로 만들어요.
  - 많이 만들 때는 `SuspendLayout` / `ResumeLayout`, 지울 때는 `Dispose`
- **버튼 하나하나에 Tag로 위치 기억하기**: 480개가 이벤트 하나를 같이 쓰고, `Tag`에 넣어 둔 (줄, 칸)으로 어느 칸인지 알아내요.
- **마우스 왼쪽 · 오른쪽 · 가운데 나누기**: `Click` 대신 `MouseUp`과 `e.Button`
- **Queue로 이어서 열기**: 빈칸(0)을 누르면 주변 빈칸이 줄줄이 열려요. 재귀 대신 `Queue`로.
- **규칙 클래스와 화면 나누기**: `MineBoard`는 `Button`을 하나도 모르고, 폼은 규칙을 하나도 몰라요.
- **판 크기에 맞춰 창 크기 바꾸기**: `ClientSize`를 코드로 계산
- **Timer로 시간 재기**, **JSON으로 최고 기록 저장**

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [MinesweeperForm.cs](MinesweeperForm.cs) | 화면 (칸 버튼 만들기, 클릭 나누기, 칸 모양 바꾸기, 시간, 기록) |
| [MinesweeperForm.Designer.cs](MinesweeperForm.Designer.cs) | 화면 배치. 칸 버튼은 여기 없어요 (코드로 만드니까) |
| [MineModels.cs](MineModels.cs) | 난이도, 게임 판(지뢰 놓기 · 열기 · 깃발), 기록 저장 (화면 코드 없음) |

- 기록 저장 위치: `%AppData%\WinFormsStudy\minesweeper-best.json`
- 단축키: **F2** = 새 게임

## 따라 해 보기 (처음 켰을 때 이 순서로 눌러 보세요)

1. 메뉴에서 **19**를 누르면 초급(9×9, 지뢰 10개) 판이 떠요. 칸 버튼 81개는 디자이너가 아니라 코드로 만든 거예요.
2. 위 **난이도**를 중급 → 고급으로 바꿔 보세요. 칸이 256개 → 480개로 바뀌고, 창 크기도 판에 맞춰 저절로 바뀌어요.
3. 아무 칸이나 **왼쪽 클릭**. 첫 칸은 절대 지뢰가 아니라서 빈칸이 넓게 열리고, 오른쪽 위 시간이 001부터 올라가요.
4. 지뢰 같은 칸에 **오른쪽 클릭** → 깃발 ⚑, 한 번 더 → ?, 한 번 더 → 원래대로. 왼쪽 위 숫자(남은 지뢰)가 깃발 수만큼 줄어요.
5. 열린 숫자 칸 주변에 깃발을 숫자만큼 꽂았으면, 그 숫자 칸을 **왼쪽 클릭**(또는 휠 클릭)해 보세요. 나머지 주변 칸이 한꺼번에 열려요.
6. 지뢰를 밟으면 😵, 다 열면 😎. 얼굴을 누르거나 **F2**를 누르면 새 게임이에요.
7. 이기면 기록이 저장되고, **최고 기록** 단추로 난이도별 기록을 볼 수 있어요.

> 아래 그림은 모두 **실제로 실행해서 찍은 화면**이에요. 빨간 번호는 표의 번호와 같아요.

## 메인 화면

![지뢰찾기 메인 화면](../../../images/19-minesweeper.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `cboLevel` | ToolStripComboBox | 난이도. 초급 9×9 · 10개 / 중급 16×16 · 40개 / 고급 30×16 · 99개. 바꾸면 새 게임 | [MinesweeperForm.cs:115](MinesweeperForm.cs#L115) |
| 2 | `btnRecords` | ToolStripButton | 난이도별 최고 기록을 메시지 상자로 | [MinesweeperForm.cs:283](MinesweeperForm.cs#L283) |
| 3 | `lblMines` | Label | 남은 지뢰 = 지뢰 수 − 깃발 수. 깃발을 너무 많이 꽂으면 음수도 돼요 | [MinesweeperForm.cs:235](MinesweeperForm.cs#L235) |
| 4 | `btnFace` | Button | 누르면 새 게임. 🙂 하는 중 / 😎 이김 / 😵 짐 | [MinesweeperForm.cs:117](MinesweeperForm.cs#L117) |
| 5 | `lblTime` | Label | 걸린 시간(초). 첫 칸을 열 때 시작, 999에서 멈춤 | [MinesweeperForm.cs:244](MinesweeperForm.cs#L244) |
| 6 | `pnlBoard` | Panel | 칸 버튼을 담는 판. `Dock = Fill` | [MinesweeperForm.cs:72](MinesweeperForm.cs#L72) |
| 7 | 칸 (덮임) | Button (코드로 만듦) | `FlatStyle.Standard` 볼록한 보통 버튼. 오른쪽 위 "?"는 물음표를 단 칸이에요 | [MinesweeperForm.cs:209](MinesweeperForm.cs#L209) |
| 8 | 칸 (열림) | Button (코드로 만듦) | `FlatStyle.Flat` 납작한 버튼 + 숫자 색 | [MinesweeperForm.cs:217](MinesweeperForm.cs#L217) |
| 9 | 칸 (깃발) | Button (코드로 만듦) | 오른쪽 클릭: 덮임 → 깃발 → ? → 덮임 | [MineModels.cs:119](MineModels.cs#L119) |
| 10 | `lblStatus` | ToolStripStatusLabel | 방금 일어난 일 (`Spring = True`로 남는 자리 다 씀) | [MinesweeperForm.cs:170](MinesweeperForm.cs#L170) |
| 11 | `lblBest` | ToolStripStatusLabel | 지금 난이도의 최고 기록 | [MinesweeperForm.cs:280](MinesweeperForm.cs#L280) |


## 졌을 때

![지뢰를 밟은 화면](../../../images/19-minesweeper-lose.png)

지뢰를 밟으면 `EndGame(won: false)`에서 타이머를 멈추고 `PaintAll()`로 480칸을 한 번에 다시 칠해요. 이때만 지뢰 위치와 틀린 깃발이 보여요.

| 번호 | 이름 | 하는 일 | 코드 |
| --- | --- | --- | --- |
| 1 | `btnFace` | 😵 얼굴. 누르면 새 게임 | [MinesweeperForm.cs:239](MinesweeperForm.cs#L239) |
| 2 | 밟은 지뢰 | 이 칸만 빨간 바탕 (`Exploded`에 기억해 둔 칸) | [MinesweeperForm.cs:188](MinesweeperForm.cs#L188) |
| 3 | 다른 지뢰 | 깃발을 안 꽂은 지뢰는 ● | [MinesweeperForm.cs:188](MinesweeperForm.cs#L188) |
| 4 | 틀린 깃발 | 지뢰가 아닌데 깃발을 꽂은 칸은 ✕ | [MinesweeperForm.cs:193](MinesweeperForm.cs#L193) |
| 5 | `lblStatus` | 진 메시지 | [MinesweeperForm.cs:258](MinesweeperForm.cs#L258) |

## 이겼을 때

![이긴 화면](../../../images/19-minesweeper-win.png)

| 번호 | 이름 | 하는 일 | 코드 |
| --- | --- | --- | --- |
| 1 | `lblMines` | 이기면 0. 남은 지뢰에 깃발이 자동으로 꽂히니까 | [MinesweeperForm.cs:237](MinesweeperForm.cs#L237) |
| 2 | `btnFace` | 😎 얼굴 | [MinesweeperForm.cs:239](MinesweeperForm.cs#L239) |
| 3 | 자동 깃발 | 깃발을 안 꽂았던 지뢰에도 깃발 | [MinesweeperForm.cs:197](MinesweeperForm.cs#L197) |
| 4 | `lblStatus` | 걸린 시간. 지금까지 기록보다 빠르면 "새 기록" | [MinesweeperForm.cs:277](MinesweeperForm.cs#L277) |
| 5 | `lblBest` | 새 기록이면 JSON에 저장하고 여기도 바뀜 | [MinesweeperForm.cs:280](MinesweeperForm.cs#L280) |

## 최고 기록 창 (`btnRecords`)

![최고 기록 창](../../../images/19-records.png)

창을 따로 만들지 않고 `MessageBox.Show`로 보여 줘요. 난이도 3개를 `Select`로 한 줄씩 글자로 바꾸고 `string.Join("\n", ...)`으로 이어 붙여요. 기록이 없는 난이도는 `-`. → [MinesweeperForm.cs:287](MinesweeperForm.cs#L287)

## 기능 흐름 따라가기

**칸 버튼 만들기** ([MinesweeperForm.cs:72](MinesweeperForm.cs#L72))

1. `pnlBoard.SuspendLayout()`: 버튼을 하나 넣을 때마다 다시 배치하지 말고 기다리라고 해요.
2. 전 판의 버튼을 `Controls.Clear()`로 빼고 하나씩 `Dispose()`해요. Clear만 하면 화면에서만 사라지고 버튼은 메모리에 남아요. ([MinesweeperForm.cs:83](MinesweeperForm.cs#L83))
3. 줄 × 칸만큼 `new Button`. 위치는 `왼쪽 여백 + 칸 번호 × 28`로 계산해요.
4. `Tag = (r, c)`로 위치를 기억하고, 모두 같은 이벤트 `Cell_MouseUp`을 연결해요. ([MinesweeperForm.cs:95](MinesweeperForm.cs#L95))
5. `ResumeLayout()` 후 판 크기에 맞춰 `ClientSize`를 다시 정해요. ([MinesweeperForm.cs:108](MinesweeperForm.cs#L108))

**칸을 누르면** ([MinesweeperForm.cs:132](MinesweeperForm.cs#L132))

1. `sender`가 누른 버튼이에요. `button.Tag`에서 (줄, 칸)을 꺼내요.
2. 누른 채로 칸 밖에 나가서 뗐으면 취소해요. (`ClientRectangle.Contains`)
3. `e.Button`으로 나눠요.
   - 오른쪽 → `ToggleMark` (깃발, 물음표)
   - 왼쪽 → 덮인 칸이면 `Open`, 열린 숫자 칸이면 `Chord`
   - 가운데(휠 누르기) → `Chord`
4. `MineBoard`가 **바뀐 칸 목록**을 돌려주면, 그 칸만 `PaintCell`로 다시 칠해요. 480칸을 매번 다 칠하지 않아요.
5. 졌거나 이겼으면 `EndGame` → 타이머 멈춤, 지뢰 다 보여 주기, 기록 저장 ([MinesweeperForm.cs:250](MinesweeperForm.cs#L250))

**첫 칸은 절대 지뢰가 아니에요** ([MineModels.cs:65](MineModels.cs#L65))

게임을 시작할 때가 아니라 **첫 칸을 연 다음에** 지뢰를 놓아요. 그때 누른 칸과 그 주변 8칸은 빼고 놓으니까, 첫 클릭에는 항상 빈칸이 넓게 열려요. ([MineModels.cs:142](MineModels.cs#L142))

**빈칸 이어서 열기** ([MineModels.cs:81](MineModels.cs#L81))

```
Queue에 누른 칸 넣기
Queue가 빌 때까지:
    하나 꺼내서 연다
    그 칸 숫자가 0이면 → 주변 8칸 중 아직 덮인 칸을 Queue에 넣는다
```

재귀(자기 자신을 다시 부르기)로도 만들 수 있지만, 고급 판에서는 한 번에 수백 칸이 열려서 호출이 아주 깊어질 수 있어요. Queue로 하면 그런 걱정이 없어요.

**주변 한꺼번에 열기 (Chord)** ([MineModels.cs:102](MineModels.cs#L102))

열린 "2" 칸 주변에 깃발이 2개 꽂혀 있으면, 그 칸을 눌렀을 때 나머지 주변 칸을 한 번에 열어요. 깃발을 잘못 꽂았으면 여기서 지뢰를 밟아요.

> 알아 두기: 버튼의 `Click` 이벤트는 **왼쪽 버튼에서만** 와요. 오른쪽 클릭을 받으려면 `MouseUp`(또는 `MouseDown`)을 써야 해요. 그리고 `MouseUp`은 칸 밖에서 손을 떼도 처음 누른 버튼으로 와서, 위치를 한 번 더 확인해요.

## 확인한 것

이 README의 그림을 찍으면서 프로그램으로 아래 10가지를 확인했어요. (모두 통과)

- 처음 초급 81칸, 고급으로 바꾸면 480칸
- 중급 첫 클릭: 지뢰가 아니고 149칸이 한꺼번에 열림, 시간은 1초부터
- 깃발 3개 → 남은 지뢰 037, 오른쪽 클릭 두 번 → 물음표
- 지뢰를 밟으면 😵, 타이머 멈춤, 밟은 칸만 빨간 바탕, 틀린 깃발은 ✕, 다른 지뢰는 ●
- 초급을 다 열면 😎, 남은 지뢰 000, 안 꽂은 지뢰에도 깃발, "새 기록" + 파일에 저장
- 최고 기록 창: "초급 42초 / 중급 182초 / 고급 -"

## 직접 해 보기

- 칸 크기를 바꿀 수 있게 하기 (`CellSize`를 상수 대신 속성으로, 메뉴에 "크게 · 보통 · 작게")
- "사용자 지정" 난이도 추가 (줄 · 칸 · 지뢰 수를 묻는 대화상자. 지뢰가 칸 수 − 9보다 많으면 막기)
- 진 다음에 **한 번만 되돌리기** (밟기 직전 상태를 기억해 두기)
- 기록을 시간만이 아니라 날짜와 함께 3등까지 저장하기 (`Dictionary<string, List<MineRecord>>`)
- 버튼 대신 `OnPaint`로 판을 직접 그려 보고, 고급 판에서 새 게임 속도 비교하기
