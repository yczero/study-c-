# C# · WinForms 공부 저장소

C# 문법부터 윈도우 프로그램(WinForms)까지, 공부하면서 정리한 노트와 직접 만든 프로그램을 모아 둔 곳이에요. 프로그램마다 **실행 화면**과 **코드 설명**이 있어서, Visual Studio가 없는 곳에서도 읽을 수 있어요.

| [동네 병원 프로그램](winforms/study-examples/WinFormsStudy/Projects/26_Hospital/README.md) | [영화관 좌석 예매](winforms/study-examples/WinFormsStudy/Projects/25_Cinema/README.md) |
| --- | --- |
| [![동네 병원 프로그램](winforms/study-examples/images/26-exam.png)](winforms/study-examples/WinFormsStudy/Projects/26_Hospital/README.md) | [![영화관 좌석 예매](winforms/study-examples/images/25-main.png)](winforms/study-examples/WinFormsStudy/Projects/25_Cinema/README.md) |
| 컨트롤 40가지 넘게 쓴 UI 모음 | C# 화면 + 파이썬 서버 + MySQL |

## 어디부터 볼까

| 하고 싶은 것 | 여기로 |
| --- | --- |
| 만든 프로그램 구경하기 | [WinForms 예제 모음](winforms/study-examples/README.md) |
| WinForms 처음부터 배우기 | [WinForms 노트](winforms/README.md) |
| 컨트롤 하나 찾아보기 | [컨트롤 사전](winforms/study-examples/WinFormsStudy/Projects/26_Hospital/CONTROLS.md) |
| C# 문법 찾아보기 | 아래 [C# 노트](#c-노트) |

## 만든 프로그램

전체 목록과 화면은 [예제 모음](winforms/study-examples/README.md)에 있어요.

| 종류 | 프로그램 |
| --- | --- |
| 기본 예제 (01~10) | 인사하기, 계산기, 피자 주문, 날짜 · 숫자, 배치, 메모장, 여러 폼, 주소록, 스톱워치, 그림판 |
| 미니 프로젝트 | [카페 키오스크](winforms/study-examples/WinFormsStudy/Projects/11_Kiosk/README.md) · [도서 대여](winforms/study-examples/WinFormsStudy/Projects/12_Library/README.md) · [파일 탐색기](winforms/study-examples/WinFormsStudy/Projects/13_Explorer/README.md) · [일정 관리](winforms/study-examples/WinFormsStudy/Projects/14_Planner/README.md) · [시험 문제](winforms/study-examples/WinFormsStudy/Projects/15_Quiz/README.md) · [지뢰찾기](winforms/study-examples/WinFormsStudy/Projects/19_Minesweeper/README.md) · [그림판](winforms/study-examples/WinFormsStudy/Projects/20_Paint/README.md) · [칸반 보드](winforms/study-examples/WinFormsStudy/Projects/21_Kanban/README.md) · [뽀모도로 타이머](winforms/study-examples/WinFormsStudy/Projects/22_Pomodoro/README.md) |
| 심화 (서버 · DB 연결) | [카페 주문 시스템](winforms/study-examples/WinFormsStudy/Projects/24_Cafe/README.md) (React 관리자 웹도 있음) · [영화관 좌석 예매](winforms/study-examples/WinFormsStudy/Projects/25_Cinema/README.md) |
| UI 모음 | [동네 병원 프로그램](winforms/study-examples/WinFormsStudy/Projects/26_Hospital/README.md) |

**실행하는 법**: 저장소를 내려받아 `winforms/study-examples/WinFormsStudy.slnx`를 Visual Studio로 열고 **F5**를 누르면 돼요. 예제 메뉴가 뜨면 버튼을 골라요. 심화 두 개는 서버와 MySQL이 필요해서 각 README의 준비 순서를 먼저 봐야 해요.

## WinForms 노트

| 부 | 내용 |
| --- | --- |
| [1부. 시작하기](winforms/01-start.md) | Visual Studio 화면, 파일 구조, 폼과 이벤트 |
| [2부. 기본 컨트롤](winforms/02-controls.md) | 글자 · 버튼 · 고르기 · 목록 · 숫자 · 날짜 · 그림 |
| [3부. 화면 구성](winforms/03-layout.md) | Dock · Anchor, 배치 패널, 메뉴, 대화상자, 여러 폼 |
| [4부. 데이터 다루기](winforms/04-data.md) | DataGridView, 데이터 바인딩, Timer와 async, JSON 저장 |

## C# 노트

C# 15 / .NET 11 기준이에요. 예제 코드는 `dotnet new console`로 만든 프로젝트의 `Program.cs`에 붙여 넣으면 실행돼요.

| 부 | 내용 |
| --- | --- |
| [1부. 기초](01-basics.md) | 변수와 자료형, 조건문과 반복문, 배열과 문자열, 메서드, 예외 처리 |
| [2부. 객체지향](02-oop.md) | 클래스, 상속과 다형성, 인터페이스, enum · record · 튜플 |
| [3부. 중급](03-intermediate.md) | 제네릭, 컬렉션, 람다와 이벤트, LINQ, 파일과 JSON |
| [4부. 심화](04-advanced.md) | 비동기, 멀티스레딩, 메모리 관리, 의존성 주입 |
| [5부. 최신 기능 + 부록](05-latest-and-appendix.md) | C# 12~15 새 기능, 단위 테스트 |

**처음이라면** C# 1~2부 → WinForms 1~2부 → 예제 01~10 → 미니 프로젝트 순서가 좋아요. C# 3~5부는 만들다가 막힐 때 찾아봐도 돼요.
