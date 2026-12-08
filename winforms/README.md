# WinForms 공부 정리

[← C# 노트로](../README.md)

C# 기초(1~2부)를 끝낸 뒤, 윈도우 화면 프로그램을 만드는 **WinForms(Windows Forms)** 를 정리한 노트이다. 장마다 화면 그림, 핵심 개념, 주요 속성·이벤트 표, 예제 코드, 연습문제가 있고, 부마다 미니 프로젝트가 있다.

- 기준: **.NET 11 + Visual Studio Community** (무료)
- WinForms 프로그램은 **Windows에서만** 실행된다.
- 그림은 실제 화면을 단순하게 다시 그린 것이다. Visual Studio 버전과 테마에 따라 실제 화면은 조금 다를 수 있다.

![Visual Studio 화면 구성](images/vs-screen.svg)

## 목차

| 부 | 내용 | 장 |
| --- | --- | --- |
| [1부. 시작하기](01-start.md) | WinForms란, Visual Studio 화면, 파일 구조, 폼·공통 속성·이벤트 | 1~4장 |
| [2부. 기본 컨트롤](02-controls.md) | Label·TextBox·Button, CheckBox·RadioButton, ComboBox·ListBox, NumericUpDown·DateTimePicker, PictureBox·Panel·GroupBox | 5~9장 |
| [3부. 화면 구성](03-layout.md) | Dock·Anchor, 배치 패널, 메뉴·상태 표시줄, 대화상자와 여러 폼 | 10~13장 |
| [4부. 데이터 다루기](04-data.md) | DataGridView, 데이터 바인딩, Timer와 async, JSON 저장 | 14~17장 |

## 실전 프로젝트

- [날씨 앱 (WeatherApp)](weather-app/README.md): 인터넷 날씨 API + 직접 그린 카드 + 다크 모드. 코드와 해설 노트, 컨트롤 사전
- [가계부 대시보드 (BudgetApp)](budget-app/README.md): 입력 컨트롤, DataGridView 데이터 바인딩, 우클릭 메뉴, 도넛·막대 차트 직접 그리기
- [WinForms 예제 모음 (WinFormsStudy)](study-examples/README.md): 디자이너로 여는 완성 예제 10개. 예제마다 볼 것, 디자이너에서 바꿔 볼 것, 직접 해 보기

## 공부 순서 추천

1. **1부**는 꼭 먼저 본다. 특히 3장(파일 구조)과 4장(이벤트)을 모르면 나머지가 다 헷갈린다.
2. **2부**는 컨트롤을 직접 하나씩 폼에 올려 보고, 속성 창에서 값을 바꿔 보면서 읽는다. 외우지 말고 "이런 속성이 있었지" 정도로 기억하면 된다.
3. **3부**까지 하면 웬만한 업무용 화면은 만들 수 있다.
4. **4부**는 C# 노트 3부(컬렉션, LINQ, JSON)와 4부(async)를 알고 보면 쉽다.

## 빈 화면에서 막힐 때

WinForms 코드는 거의 다 **"언제(이벤트) → 무엇을(코드)"** 의 반복이다. 막히면 이 순서로 생각한다.

1. 화면에 무엇이 필요한지 종이에 그린다.
2. 컨트롤을 놓고 **Name**부터 정한다. (`txtName`, `btnSave` …)
3. 코드가 **언제** 실행돼야 하는지 정한다. → 버튼 클릭? 글자 바뀔 때? 폼이 열릴 때?
4. 그 이벤트 안에 할 일을 **한글 주석**으로 먼저 쓴다.
5. 주석을 한 줄씩 코드로 바꾼다. 모르는 한 줄만 검색한다.

## 미니 프로젝트 체크리스트

- [ ] 1부: BMI 계산기
- [ ] 2부: 할 일 목록
- [ ] 3부: 메모장 (메뉴, 파일 열기·저장)
- [ ] 4부: 주소록 (DataGridView + JSON 저장)

## 참고

- [Windows Forms 공식 문서 (한국어)](https://learn.microsoft.com/ko-kr/dotnet/desktop/winforms/)
- [컨트롤 목록](https://learn.microsoft.com/ko-kr/dotnet/desktop/winforms/controls/)
