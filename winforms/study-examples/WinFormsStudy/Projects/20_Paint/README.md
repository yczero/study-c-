# 20 미니 그림판 (미니 프로젝트)

[← 예제 모음으로](../../../README.md)

윈도우 그림판을 작게 만든 거예요. 도구와 색, 굵기를 고르고 마우스로 그려요. 잘못 그리면 Ctrl+Z로 되돌리고, 다 그리면 PNG · JPG · BMP로 저장해요. 저장하지 않고 닫으려고 하면 "저장할까요?" 하고 물어봐요.

**새로 나오는 것**
- **MenuStrip**: 파일 · 편집 메뉴, `&`로 Alt 단축키, `ShortcutKeys`로 Ctrl+N · O · S · Z · Y
- **대화상자 세 가지**: `ColorDialog`(색 고르기), `OpenFileDialog`(열기), `SaveFileDialog`(저장)
- **Bitmap에 직접 그리기**: `Graphics.FromImage`로 그림 파일 자체에 그리고, PictureBox는 보여 주기만 해요.
- **두 겹으로 그리기**: 끄는 동안의 도형은 Paint 이벤트에서 미리 보기만 하고, 마우스를 뗄 때 진짜 그림에 그려요.
- **실행 취소 · 다시 실행**: 바꾸기 전 그림을 복사해서 쌓아 두기 (`List` + `Stack`)
- **채우기**: 같은 색으로 이어진 영역 칠하기. `LockBits`로 점 40만 개를 빠르게 다루기
- **닫을 때 저장 확인**: `FormClosing` 이벤트에서 `e.Cancel = true`
- ToolStrip 버튼을 라디오 버튼처럼 하나만 눌리게 하기, TrackBar, 사용하지 않을 때 꺼 두기(`Enabled`)

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [PaintForm.cs](PaintForm.cs) | 화면 (마우스로 그리기, 도구 · 색 고르기, 메뉴, 열기 · 저장, 닫을 때 확인) |
| [PaintForm.Designer.cs](PaintForm.Designer.cs) | 화면 배치, 메뉴 항목과 단축키, 대화상자 설정 |
| [PaintModels.cs](PaintModels.cs) | 도구 종류, 도형 그리기, 채우기, 실행 취소 기록 (화면 코드 없음) |

## 따라 해 보기 (처음 켰을 때 이 순서로 눌러 보세요)

1. 메뉴에서 **20**을 누르면 흰 그림(800 × 500)이 떠요. 제목은 "20 미니 그림판 - 제목 없음", 실행 취소는 꺼져 있어요.
2. 하늘색 칸을 누르고 **채우기** 도구로 그림을 한 번 눌러 보세요. 아래에 "400,000개 점을 칠했어요."가 나와요. 800 × 500 = 40만 점이 한 번에 칠해진 거예요.
3. **원** 도구 + **도형 속 채우기**에 체크하고 끌어서 해를 그려요. 끄는 동안은 미리 보기만 보이고, 마우스를 떼야 진짜로 그려져요.
4. 무언가 그리면 제목 끝에 **\***가 붙고 **실행 취소**가 켜져요. Ctrl+Z → Ctrl+Y로 되돌렸다 다시 해 보세요.
5. **파일 → 다른 이름으로 저장**에서 이름 끝을 .png · .jpg · .bmp로 바꿔 저장해 보세요. 확장자로 형식이 정해져요.
6. 저장하지 않고 X를 누르면 "바뀐 그림을 저장할까요?"가 떠요. **취소**를 누르면 창이 안 닫혀요.

> 아래 그림은 모두 **실제로 실행해서 찍은 화면**이에요. 빨간 번호는 표의 번호와 같아요.

## 메인 화면

![미니 그림판 메인 화면](../../../images/20-paint.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `mnuFile` | ToolStripMenuItem | 새로 만들기 Ctrl+N · 열기 Ctrl+O · 저장 Ctrl+S · 다른 이름으로 저장 Ctrl+Shift+S · 끝내기 | [PaintForm.Designer.cs:84](PaintForm.Designer.cs#L84) |
| 2 | `mnuEdit` | ToolStripMenuItem | 실행 취소 Ctrl+Z · 다시 실행 Ctrl+Y · 모두 지우기 | [PaintForm.Designer.cs:135](PaintForm.Designer.cs#L135) |
| 3 | `btnPen` ~ `btnFill` | ToolStripButton | 도구 6개. 누른 것만 `Checked` (파란 바탕) | [PaintForm.cs:107](PaintForm.cs#L107) |
| 4 | `btnUndo`, `btnRedo` | ToolStripButton | 편집 메뉴와 같은 이벤트. 되돌릴 게 없으면 꺼짐 | [PaintForm.cs:94](PaintForm.cs#L94) |
| 5 | `flpPalette` | FlowLayoutPanel | 색 칸 16개 (코드로 만든 Panel). 누르면 그 색으로 | [PaintForm.cs:116](PaintForm.cs#L116) |
| 6 | `pnlCurrentColor` | Panel | 지금 색. 누르면 색 대화상자 | [PaintForm.cs:148](PaintForm.cs#L148) |
| 7 | `btnMoreColors` | Button | 색 대화상자 (`colorDialog1`, `FullOpen = True`) | [PaintForm.cs:148](PaintForm.cs#L148) |
| 8 | `trbSize` | TrackBar | 굵기 1~40 px | [PaintForm.cs:154](PaintForm.cs#L154) |
| 9 | `chkFill` | CheckBox | 사각형 · 원을 속까지 칠하기. 다른 도구일 때는 꺼짐 | [PaintForm.cs:112](PaintForm.cs#L112) |
| 10 | `picCanvas` | PictureBox | 그림. 마우스 누름 · 움직임 · 뗌 · Paint 이벤트를 받아요 | [PaintForm.cs:162](PaintForm.cs#L162) |
| 11 | `lblPos` | ToolStripStatusLabel | 마우스 위치 (그림 좌표) | [PaintForm.cs:195](PaintForm.cs#L195) |
| 12 | `lblImageSize` | ToolStripStatusLabel | 그림 크기 | [PaintForm.cs:83](PaintForm.cs#L83) |
| 13 | `lblStatus` | ToolStripStatusLabel | 방금 한 일 | [PaintForm.cs:236](PaintForm.cs#L236) |


## 파일 메뉴 (클릭하거나 Alt+F)

![파일 메뉴](../../../images/20-paint-menu.png)

메뉴 글자의 `(&F)`처럼 `&` 뒤 글자가 Alt 단축키가 돼요. 오른쪽의 Ctrl+N 같은 글자는 `ShortcutKeys`를 정하면 저절로 붙어요. ([PaintForm.Designer.cs:92](PaintForm.Designer.cs#L92))

| 번호 | 이름 | 하는 일 | 코드 |
| --- | --- | --- | --- |
| 1 | `mnuNew` | 저장 확인 → 흰 그림 새로 | [PaintForm.cs:271](PaintForm.cs#L271) |
| 2 | `mnuOpen` | 저장 확인 → `openFileDialog1` → 그림 읽기 | [PaintForm.cs:276](PaintForm.cs#L276) |
| 3 | `mnuSave` | 저장한 적이 없으면 "다른 이름으로 저장"으로 | [PaintForm.cs:305](PaintForm.cs#L305) |
| 4 | `mnuSaveAs` | `saveFileDialog1` → 확장자(.png · .jpg · .bmp)로 형식 고르기 | [PaintForm.cs:313](PaintForm.cs#L313) |
| 5 | `mnuExit` | `Close()`만 부름. 저장 확인은 `FormClosing`에서 | [PaintForm.cs:309](PaintForm.cs#L309) |

## 도형 그리는 중 (사각형 도구로 끄는 동안)

![사각형 미리 보기](../../../images/20-paint-shape.png)

| 번호 | 이름 | 하는 일 | 코드 |
| --- | --- | --- | --- |
| 1 | `btnRect` | 사각형 도구. 누른 버튼만 `Checked` | [PaintForm.cs:107](PaintForm.cs#L107) |
| 2 | `chkFill` | 사각형 · 원일 때만 켜짐 | [PaintForm.cs:112](PaintForm.cs#L112) |
| 3 | 미리 보기 | `_image`가 아니라 Paint 이벤트에서만 그린 사각형. 마우스를 떼야 진짜 그림에 들어가요 | [PaintForm.cs:228](PaintForm.cs#L228) |
| 4 | `lblPos` | 지금 마우스 위치 = 사각형의 끝점 | [PaintForm.cs:195](PaintForm.cs#L195) |

## 저장 확인 창 (바뀐 그림이 있는데 닫거나 새로 만들거나 열 때)

![저장 확인 창](../../../images/20-paint-confirm.png)

`MessageBox.Show(..., MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)`의 답에 따라 계속할지 정해요. → [PaintForm.cs:347](PaintForm.cs#L347)

| 번호 | 누르면 | 결과 | 코드 |
| --- | --- | --- | --- |
| 1 | 예 | 저장. 저장 대화상자에서 취소하면 계속하지 않아요 | [PaintForm.cs:355](PaintForm.cs#L355) |
| 2 | 아니요 | 저장 안 하고 계속 (그림은 버려짐) | [PaintForm.cs:356](PaintForm.cs#L356) |
| 3 | 취소 | 아무것도 안 함. 닫는 중이었으면 `e.Cancel = true` | [PaintForm.cs:364](PaintForm.cs#L364) |

## 기능 흐름 따라가기

**펜으로 그리기**

1. `MouseDown`: 그리기 전 그림을 `_history`에 복사해 두고, 시작점을 기억해요. 클릭만 해도 점이 찍히게 작은 원을 하나 그려요. ([PaintForm.cs:162](PaintForm.cs#L162))
2. `MouseMove`: 지난 위치에서 지금 위치까지 짧은 선을 `_image`에 그려요. 점이 아니라 선으로 이어서, 마우스를 빨리 움직여도 끊기지 않아요. ([PaintForm.cs:192](PaintForm.cs#L192))
3. `MouseUp`: 그리기 끝. 제목에 `*`를 붙이고 실행 취소 버튼을 켜요. ([PaintForm.cs:214](PaintForm.cs#L214))

지우개는 펜과 똑같고, 색만 흰색이에요.

**사각형 · 원 · 직선: 두 겹으로 그리기**

```
마우스 누름   → 시작점 기억
마우스 움직임 → 끝점만 바꾸고 Invalidate()   ← _image는 안 건드림
Paint 이벤트  → PictureBox가 _image를 그린 위에 도형을 "미리 보기"로 그림
마우스 뗌     → 이제 _image에 진짜로 그림
```

미리 보기를 `_image`에 바로 그리면 마우스를 움직일 때마다 도형이 계속 남아서 화면이 도형으로 가득 차요. 그래서 끄는 동안은 화면에만 그렸다가, 다음 Paint 때 지워지게 둬요. ([PaintForm.cs:228](PaintForm.cs#L228))

**채우기** ([PaintModels.cs:64](PaintModels.cs#L64))

1. 누른 점의 색을 기억해요. 칠할 색과 같으면 바로 끝내요. 이 검사가 없으면 칠한 곳을 또 칠하면서 끝없이 돌아요. ([PaintModels.cs:80](PaintModels.cs#L80))
2. `LockBits`로 그림 전체를 `int` 배열 하나로 꺼내요. `GetPixel`로 점을 하나씩 읽으면 800×500 = 40만 번이라 몇 초씩 걸려요. ([PaintModels.cs:70](PaintModels.cs#L70))
3. `Stack`으로 칠해요. 한 줄에서 왼쪽 끝을 찾은 뒤, 오른쪽으로 가면서 칠하고 위아래 줄에서 칠할 곳을 찾아 넣어요.
4. 배열을 그림에 다시 넣고 `UnlockBits`. 이건 `finally`에 넣어서 중간에 오류가 나도 꼭 풀어요.

**실행 취소** ([PaintModels.cs:138](PaintModels.cs#L138))

- 그림을 바꾸기 **직전에** 그림 전체를 복사해서 쌓아요. 되돌리기는 가장 최근 복사본을 꺼내서 보여 주는 거예요.
- 되돌릴 때 지금 그림은 "다시 실행" 쪽에 쌓아요. 그러다 새로 그리면 다시 실행할 것들은 버려요.
- 한 장이 약 1.6MB라서 30장까지만 기억해요. 넘으면 가장 오래된 것을 버리는데, `Stack`은 바닥을 뺄 수 없어서 `List`를 써요. ([PaintModels.cs:143](PaintModels.cs#L143))

**닫을 때 저장 확인** ([PaintForm.cs:347](PaintForm.cs#L347))

X 버튼, Alt+F4, 끝내기 메뉴 모두 `FormClosing` 이벤트를 거쳐요. 여기서 "예 / 아니요 / 취소"를 묻고, 취소하거나 저장 대화상자에서 취소하면 `e.Cancel = true`로 닫기를 멈춰요. 새로 만들기와 열기도 같은 `ConfirmDiscard`를 써요. ([PaintForm.cs:362](PaintForm.cs#L362))

> 알아 두기: `Image.FromFile`로 그림을 열면 프로그램이 그 파일을 계속 잡고 있어서, 같은 이름으로 다시 저장할 때 "GDI+에서 일반 오류가 발생했습니다"가 나요. 그래서 `Stream`으로 읽은 다음 새 `Bitmap`에 옮겨 그리고 Stream은 바로 닫아요. ([PaintForm.cs:284](PaintForm.cs#L284))

## 확인한 것

이 README의 그림을 찍으면서 프로그램으로 아래 10가지를 확인했어요. (모두 통과)

- 처음: 제목 "제목 없음", 실행 취소 꺼짐, 펜이 눌려 있음
- 흰 그림을 채우기 → "400,000개 점을 칠했어요."
- 그린 뒤 제목에 *, 실행 취소 켜짐
- 실행 취소 → 마지막 그림이 사라짐, 다시 실행 → 원래 그림과 점 하나까지 같음
- 저장 메뉴의 단축키가 Ctrl+S
- 사각형을 끄는 동안 진짜 그림(`_image`)은 그대로, 마우스를 떼면 그림에 들어감
- 저장 확인 창에서 취소 → 계속 안 하고 그림도 그대로

## 직접 해 보기

- 오른쪽 버튼으로 그리면 "두 번째 색"으로 그리기 (`_color2`, 팔레트도 오른쪽 클릭으로 고르기)
- 스포이트 도구: 누른 곳의 색을 지금 색으로 (`_image.GetPixel`)
- 글자 도구: 누른 곳에 `TextBox`를 띄우고, Enter를 치면 `g.DrawString`으로 그림에 넣기
- 그림 크기 바꾸기 메뉴 (새 `Bitmap`에 옮겨 그리기, `picCanvas.Size`도 같이)
- Shift를 누른 채 끌면 정사각형 · 정원 (`ModifierKeys.HasFlag(Keys.Shift)`)
- 최근에 연 파일 5개를 파일 메뉴에 보여 주기 (메뉴 항목을 코드로 만들기)
