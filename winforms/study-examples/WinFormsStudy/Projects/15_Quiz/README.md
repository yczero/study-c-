# 15 시험 문제 프로그램 (미니 프로젝트)

[← 예제 모음으로](../../../README.md)

이름과 과목을 고르고 시험을 본 다음, 점수와 유형별 정답률 차트를 보고, 틀린 문제만 다시 풀어요. 문제는 **문제 은행** 화면에서 직접 추가·수정할 수 있어요.

**새로 나오는 것**
- **UserControl 직접 만들기**: 문제 유형마다 하나씩 만들고, 부모 클래스 하나를 같이 물려받아요.
- **이벤트 직접 만들기**: `AnswerChanged`
- **컨트롤을 코드로 만들어 넣기**: 번호 버튼, 보기
- **패널 3개를 겹쳐 두고 하나만 보이기**
- **`Paint`로 막대 차트 직접 그리기**
- **`DialogResult.Retry`로 "다시 하기" 알려 주기**

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [QuizStartForm.cs](QuizStartForm.cs) | 시작 화면. 시험 → 결과 → 다시 풀기 흐름을 이끄는 곳 |
| [QuizExamForm.cs](QuizExamForm.cs) | 시험 화면 (번호 버튼, 문제 바꾸기, 타이머, 제출) |
| [QuizResultForm.cs](QuizResultForm.cs) | 결과 화면 (점수, 차트 그리기, 해설) |
| [QuestionView.cs](QuestionView.cs) | 문제 컨트롤 3개의 **부모 클래스** + 유형에 맞는 컨트롤 골라 만들기 |
| [ChoiceView.cs](ChoiceView.cs) | 객관식 · 여러 개 고르기 (보기를 코드로 만듦) |
| [OxView.cs](OxView.cs) | O/X |
| [ShortAnswerView.cs](ShortAnswerView.cs) | 단답형 |
| [QuestionBankForm.cs](QuestionBankForm.cs) | 문제 은행 (과목 트리 + 문제 표) |
| [QuestionEditDialog.cs](QuestionEditDialog.cs) | 문제 추가·수정 창 |
| [QuizModels.cs](QuizModels.cs) | 문제·기록 데이터 + 채점 · 뽑기 · 검사 · 저장 (화면 코드 없음) |

- 저장 위치: `%AppData%\WinFormsStudy\quiz-bank.json`(문제), `quiz-history.json`(기록)
- 처음 실행하면 예시 문제 22개로 시작해요. 과목은 C# 기초, WinForms, 일반 상식이에요.

## 시작 화면

![시작 화면](../../../images/15-start.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `txtName` | TextBox | 이름. 비어 있으면 ErrorProvider | [QuizStartForm.cs:76](QuizStartForm.cs#L76) |
| 2 | `cboSubject` | ComboBox | 과목. 맨 위는 "전체 섞기" | [QuizStartForm.cs:52](QuizStartForm.cs#L52) |
| 3 | `lblAvailable` | Label | 그 과목 문제 수. 과목을 바꿀 때마다 `nudCount.Maximum`도 바꿈 | [QuizStartForm.cs:63](QuizStartForm.cs#L63) |
| 4 | `nudCount` | NumericUpDown | 몇 문제 볼지 | — |
| 5 | `cboTime` | ComboBox | 제한 시간. 항목 순서와 같은 순서의 배열 `TimeMinutes`로 분을 꺼냄 | [QuizStartForm.cs:20](QuizStartForm.cs#L20) |
| 6 | `chkShuffle` | CheckBox | 보기 순서 섞기 | [QuizModels.cs:80](QuizModels.cs#L80) |
| 7 | `btnStart` | Button | 시험 시작 (`AcceptButton`이라 Enter로도 눌림) | [QuizStartForm.cs:74](QuizStartForm.cs#L74) |
| 8 | `btnBank` | Button | 문제 은행 열기 | [QuizStartForm.cs:119](QuizStartForm.cs#L119) |
| 9 | `dgvHistory` | DataGridView | 최근 기록 (최근 것이 위). 점수 칸은 계산 속성 `ScoreText` | [QuizStartForm.cs:71](QuizStartForm.cs#L71) |

## 시험 화면 (여러 개 고르기 문제)

![시험 화면](../../../images/15-exam.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `lblInfo` | Label | 이름 · 과목 · 문제 수 | — |
| 2 | `lblTimer` | Label | 남은 시간 (`timer1`이 1초마다 갱신). 30초 남으면 노란 글씨, 0이면 자동 제출 | [QuizExamForm.cs:130](QuizExamForm.cs#L130) |
| 3 | `flpNumbers` | FlowLayoutPanel | 번호 버튼. 문제 수만큼 **코드로** 만듦. 흰색 = 안 풂, 파랑 = 풂, 노랑 = 나중에 보기 | [QuizExamForm.cs:45](QuizExamForm.cs#L45) |
| 4 | `lblQuestionNo` | Label | 몇 번째 문제 · 유형 | — |
| 5 | `lblQuestionText` | Label | 문제 글 | — |
| 6 | `_view` | ChoiceView (UserControl) | 문제 유형에 맞는 컨트롤. 문제를 바꿀 때마다 **버리고 새로 만듦** | [QuizExamForm.cs:68](QuizExamForm.cs#L68) |
| 7 | `btnPrev` | Button | 이전 문제 (첫 문제면 꺼짐) | [QuizExamForm.cs:118](QuizExamForm.cs#L118) |
| 8 | `btnNext` | Button | 다음 문제 (마지막 문제면 꺼짐) | 〃 |
| 9 | `chkMark` | CheckBox | 나중에 보기. `Appearance = Button`이라 눌린 채로 있는 버튼처럼 보임 | [QuizExamForm.cs:121](QuizExamForm.cs#L121) |
| 10 | `btnSubmit` | Button | 제출. 안 푼 문제가 있으면 한 번 물어봄 | [QuizExamForm.cs:149](QuizExamForm.cs#L149) |

**6번은 디자이너에 없어요.** 시험 화면 디자이너에는 빈 패널 `pnlAnswer`만 있고, 코드가 문제마다 컨트롤을 만들어 넣어요. 문제 유형마다 들어가는 컨트롤은 이래요.

| O/X 문제 → `OxView` | 단답형 문제 → `ShortAnswerView` |
| --- | --- |
| ![O/X 문제](../../../images/15-exam-ox.png) | ![단답형 문제](../../../images/15-exam-short.png) |
| `rdoO`, `rdoX`: RadioButton(`Appearance = Button`). 눌린 색은 `FlatAppearance.CheckedBackColor` | `txtAnswer`: TextBox. 글자를 칠 때마다 `AnswerChanged` |

## 결과 화면

![결과 화면](../../../images/15-result.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `lblScore` | Label | 점수. 80점 이상 초록, 50점 이상 주황, 아니면 빨강 | [QuizResultForm.cs:33](QuizResultForm.cs#L33) |
| 2 | `lblDetail` | Label | 맞은 수, 걸린 시간 | — |
| 3 | `picChart` | PictureBox | 유형별 정답률 막대. **차트 컨트롤 없이** `Paint` 이벤트에서 직접 그림 | [QuizResultForm.cs:81](QuizResultForm.cs#L81) |
| 4 | `chkWrongOnly` | CheckBox | 틀린 문제만 보기 | [QuizResultForm.cs:43](QuizResultForm.cs#L43) |
| 5 | `lvReview` | ListView | 문제별 ○/×. 틀린 줄은 빨간 글씨 (`item.ForeColor`) | 〃 |
| 6 | `txtReview` | TextBox | 고른 문제의 내 답 · 정답 · 해설 | [QuizResultForm.cs:65](QuizResultForm.cs#L65) |
| 7 | `btnRetryWrong` | Button | 틀린 문제 다시 풀기 → `DialogResult = Retry`로 창을 닫음 | [QuizResultForm.cs:110](QuizResultForm.cs#L110) |
| 8 | `btnClose` | Button | 닫기 (`DialogResult = Cancel`, Esc 키) | — |

## 문제 은행

![문제 은행](../../../images/15-bank.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `tvSubjects` | TreeView | "전체" 아래에 과목들. 노드의 `Tag`에 과목 이름을 붙여 둠 | [QuestionBankForm.cs:28](QuestionBankForm.cs#L28) |
| 2 | `dgvQuestions` | DataGridView | 고른 과목의 문제. 더블클릭하면 수정 | [QuestionBankForm.cs:47](QuestionBankForm.cs#L47) |
| 3 | `btnAdd` | Button | 추가 (번호 = 가장 큰 번호 + 1) | [QuestionBankForm.cs:56](QuestionBankForm.cs#L56) |
| 4 | `btnEdit` | Button | 수정 (같은 자리에 바꿔 끼우기) | [QuestionBankForm.cs:67](QuestionBankForm.cs#L67) |
| 5 | `btnDelete` | Button | 삭제 (확인 창) | [QuestionBankForm.cs:85](QuestionBankForm.cs#L85) |
| 6 | `lblCount` | Label | 지금 과목의 문제 수 | — |
| 7 | `lblStatus` | Label | 방금 한 일 | [QuestionBankForm.cs:95](QuestionBankForm.cs#L95) |
| 8 | `btnClose` | Button | 닫기 | — |

왼쪽과 오른쪽 사이 막대는 `SplitContainer`예요. 끌어서 너비를 바꿀 수 있어요.

## 문제 추가·수정 창

![문제 수정 창](../../../images/15-edit.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `cboSubject` | ComboBox | 과목. `DropDown`이라 목록에 없는 새 과목도 쓸 수 있음 | — |
| 2 | `cboType` | ComboBox | 유형. 바꾸면 아래 정답 칸이 바뀜 | [QuestionEditDialog.cs:46](QuestionEditDialog.cs#L46) |
| 3 | `txtText` | TextBox | 문제 글 (`Multiline`) | — |
| 4 | `dgvChoices` | DataGridView | 보기 표. 맨 아래 `*` 줄에 쓰면 줄이 늘어남 (`AllowUserToAddRows`) | [QuestionEditDialog.cs:68](QuestionEditDialog.cs#L68) |
| 5 | `colCorrect` | DataGridViewCheckBoxColumn | 정답 체크 | 〃 |
| 6 | `txtExplain` | TextBox | 해설 | — |
| 7 | `btnOk` | Button | 저장 → 검사 → 통과하면 OK | [QuestionEditDialog.cs:88](QuestionEditDialog.cs#L88) |
| 8 | `btnCancel` | Button | 취소 | — |

**정답 칸 3개가 같은 자리에 겹쳐 있어요.** `pnlChoices`(보기 표), `pnlOx`(O/X 버튼), `pnlShort`(인정할 답 목록)가 같은 `Location`에 있고, 유형에 맞는 패널 하나만 `Visible = true`예요. 디자이너에서는 패널이 겹쳐 보이기 때문에 **문서 개요** 창(보기 → 다른 창 → 문서 개요)에서 골라야 편해요.

### 검사에 걸렸을 때 (정답이 3개인데 유형을 "객관식"으로 바꿈)

![검사 오류](../../../images/15-edit-error.png)

| 번호 | 이름 | 하는 일 |
| --- | --- | --- |
| 1 | `cboType` | 객관식으로 바꿈 |
| 2 | `pnlChoices` | 문제가 있는 칸 옆에 ErrorProvider 빨간 느낌표 |
| 3 | `lblError` | 무엇이 문제인지 글로 보여 줌 (느낌표는 마우스를 올려야 글이 보여서) |

검사 규칙은 화면이 아니라 `QuizService.Validate`에 있어요. → [QuizModels.cs:111](QuizModels.cs#L111)

## 기능 흐름 따라가기

**UserControl 3개를 하나처럼 쓰기**

1. `ChoiceView`, `OxView`, `ShortAnswerView`가 모두 `QuestionView`를 물려받아요. ([QuestionView.cs:7](QuestionView.cs#L7))
2. `QuestionView`에는 셋이 같이 쓰는 것만 있어요.
   - `ShowQuestion(문제)`: 화면 꾸미기
   - `Answer`: 지금 고른 답
   - `AnswerChanged`: 답이 바뀌었다는 알림
3. 자식마다 `override`로 자기 방식대로 구현해요. 예를 들어 `OxView`의 `Answer`는 "O 버튼이 눌렸으면 `["O"]`"예요. ([OxView.cs:24](OxView.cs#L24))
4. 시험 화면은 `QuestionView.Create(문제)`만 부르고, 어떤 컨트롤이 왔는지는 신경 쓰지 않아요. ([QuestionView.cs:23](QuestionView.cs#L23))

**내가 만든 이벤트 `AnswerChanged`**

1. `QuestionView`에 `public event EventHandler? AnswerChanged;`를 선언해요.
2. 자식 컨트롤이 답이 바뀔 때 `OnAnswerChanged()`를 불러요.
   - 객관식: RadioButton/CheckBox의 `CheckedChanged`에서 불러요. ([ChoiceView.cs:35](ChoiceView.cs#L35))
   - 단답형: TextBox의 `TextChanged`에서 불러요.
3. 시험 화면은 `_view.AnswerChanged += View_AnswerChanged`로 구독하고, 알림이 오면 답을 저장하고 번호 버튼 색을 바꿔요. ([QuizExamForm.cs:97](QuizExamForm.cs#L97))

> 버튼의 `Click`이나 TextBox의 `TextChanged`도 이것과 똑같은 방식으로 만들어진 이벤트예요.

**채점** ([QuizModels.cs:98](QuizModels.cs#L98))

- 객관식·O/X·여러 개 고르기: 고른 답 묶음이 정답 묶음과 **똑같아야** 정답이에요. 여러 개 고르기에서 하나라도 빠지거나 더 고르면 틀려요.
- 단답형: 띄어쓰기와 대소문자를 지우고, 인정하는 답 중 하나와 같으면 정답이에요.
- 보기를 섞어도 맞게 채점하려고 **번호 대신 보기 글자**로 비교해요.

**시험 → 결과 → 다시 풀기** ([QuizStartForm.cs:89](QuizStartForm.cs#L89))

1. 시험 창을 `ShowDialog()`로 열어요. 제출하면 `DialogResult = OK`로 닫히고, 시작 화면이 `exam.Result`를 읽어요.
2. 기록을 저장하고, 결과 창을 `ShowDialog()`로 열어요.
3. 결과 창에서 "틀린 문제 다시 풀기"를 누르면 `DialogResult.Retry`가 돌아와요. 그러면 `WrongQuestions`로 1번부터 다시 해요(`while` 반복).

**시간이 다 되면** ([QuizExamForm.cs:162](QuizExamForm.cs#L162))

`timer1.Stop()`을 **먼저** 해요. 안내 창(`MessageBox`)이 떠 있는 동안에도 Timer의 `Tick`은 계속 오기 때문에, 멈추지 않으면 제출이 여러 번 될 수 있어요.

## 직접 해 보기

- 문제를 "나중에 보기" 한 것만 모아 보는 버튼 만들기 (`_marked` 배열 사용)
- 결과 차트에 "과목별 정답률"도 그리기 (`_byType`처럼 `GroupBy(q => q.Subject)`)
- 새 문제 유형 "순서 맞추기" 만들기 (`QuestionView`를 물려받는 `OrderView` + `QuestionType`에 하나 추가 + `Create`에 한 줄)
- 시험 중에 키보드 ←/→로 이전/다음 (폼 `KeyPreview = true` + `KeyDown`)
- 시작 화면 기록 표를 더블클릭하면 그 사람 기록만 보기
