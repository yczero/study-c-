# 11 카페 키오스크 (미니 프로젝트)

[← 예제 모음으로](../../../README.md)

메뉴를 눌러 장바구니에 담고, 수량을 바꾸고, 결제하면 영수증이 나오는 주문 화면이에요.

**새로 나오는 것**: 버튼을 코드로 여러 개 만들기, 라디오버튼을 버튼 모양으로(`Appearance = Button`), 표 안의 버튼(`DataGridViewButtonColumn`), 옵션 창(`ShowDialog`), 인쇄 미리보기(`PrintDocument`, `PrintPreviewDialog`)

## 파일

| 파일 | 하는 일 |
| --- | --- |
| [KioskForm.cs](KioskForm.cs) | 메인 화면의 이벤트 처리 (메뉴 버튼, 장바구니 표, 결제, 영수증 그리기) |
| [KioskForm.Designer.cs](KioskForm.Designer.cs) | 메인 화면의 컨트롤 배치 (디자이너가 만드는 코드) |
| [KioskOptionDialog.cs](KioskOptionDialog.cs) | HOT/ICE · 크기 · 샷 추가를 고르는 창 |
| [KioskModels.cs](KioskModels.cs) | 메뉴, 옵션, 장바구니 계산 (화면 코드 없음) |

## 메인 화면

![키오스크 메인 화면](../../../images/11-kiosk.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `lblTitle` | Label | 가게 이름 | — |
| 2 | `lblOrderNo` | Label | 다음 주문번호. 결제할 때마다 +1 | [KioskForm.cs:147](KioskForm.cs#L147) |
| 3 | `rdoCoffee` | RadioButton | 카테고리 버튼. `Appearance = Button`이라 버튼처럼 보이지만 라디오버튼이라 하나만 눌림 | [KioskForm.cs:49](KioskForm.cs#L49) |
| 4 | `rdoTea` | RadioButton | 〃 (`Tag` = "차 · 에이드") | 〃 |
| 5 | `rdoDessert` | RadioButton | 〃 (`Tag` = "디저트") | 〃 |
| 6 | `flpMenu` | FlowLayoutPanel | 메뉴 버튼이 들어가는 곳. 버튼은 **코드로** 만들어서 넣음 | [KioskForm.cs:56](KioskForm.cs#L56) |
| 7 | `dgvCart` | DataGridView | 장바구니 표. 바인딩 없이 줄을 직접 넣음 | [KioskForm.cs:99](KioskForm.cs#L99) |
| 8 | `colMinus` | DataGridViewButtonColumn | 표 안의 − 버튼 | [KioskForm.cs:113](KioskForm.cs#L113) |
| 9 | `colPlus` | DataGridViewButtonColumn | 표 안의 + 버튼 | 〃 |
| 10 | `lblTotal` | Label | 합계 금액 | [KioskForm.cs:107](KioskForm.cs#L107) |
| 11 | `btnClear` | Button | 장바구니 비우기 (확인 창) | [KioskForm.cs:125](KioskForm.cs#L125) |
| 12 | `btnPay` | Button | 결제 → 영수증 미리보기 → 주문번호 +1 | [KioskForm.cs:135](KioskForm.cs#L135) |

## 옵션 창 (메뉴를 누르면 뜸)

![옵션 선택 창](../../../images/11-kiosk-option.png)

| 번호 | 이름 | 종류 | 하는 일 | 코드 |
| --- | --- | --- | --- | --- |
| 1 | `lblItem` | Label | 고른 메뉴 이름 | [KioskOptionDialog.cs:17](KioskOptionDialog.cs#L17) |
| 2 | `grpTemp` | GroupBox | 안에 `rdoHot`, `rdoIce`. 같은 GroupBox 안의 라디오버튼끼리 하나만 선택됨 | — |
| 3 | `grpSize` | GroupBox | 안에 `rdoRegular`, `rdoLarge`(+500원) | — |
| 4 | `nudShot` | NumericUpDown | 샷 추가 0~3 (커피만 켜짐) | [KioskOptionDialog.cs:18](KioskOptionDialog.cs#L18) |
| 5 | `lblPrice` | Label | 옵션까지 더한 가격. 옵션을 바꿀 때마다 다시 계산 | [KioskOptionDialog.cs:28](KioskOptionDialog.cs#L28) |
| 6 | `btnOk` | Button | `DialogResult = OK` → 창이 닫히고 장바구니에 담김 | [KioskForm.cs:90](KioskForm.cs#L90) |
| 7 | `btnCancel` | Button | `DialogResult = Cancel` → 안 담음 | 〃 |

## 영수증 (결제하면 인쇄 미리보기로 뜸)

![영수증](../../../images/11-kiosk-receipt.png)

종이에 그리는 것도 화면에 그리는 것과 같은 `Graphics`를 써요. `printDocument1_PrintPage`가 한 장을 그릴 때마다 불리고, 그 안에서 `DrawString`, `DrawLine`으로 글자와 선을 그려요. → [KioskForm.cs:159](KioskForm.cs#L159)

## 기능 흐름 따라가기

**메뉴를 눌러 장바구니에 담기**

1. 카테고리 버튼(3~5)을 누름 → `Category_CheckedChanged` → `ShowMenu("커피")`
2. `ShowMenu`가 `MenuBoard` 목록에서 그 카테고리만 골라 버튼을 `new Button`으로 만들어 `flpMenu`에 넣음. 버튼의 `Tag`에 메뉴 정보를 붙여 둠
3. 메뉴 버튼을 누름 → `MenuButton_Click` → `Tag`에서 메뉴를 꺼냄 → 옵션 창 `ShowDialog`
4. OK면 `_cart.Add(메뉴, 옵션)` → 같은 메뉴·같은 옵션이 있으면 수량만 +1 ([KioskModels.cs:43](KioskModels.cs#L43))
5. `RefreshCart()`가 표를 지우고 다시 채움, 합계 갱신

**표 안의 − / + 버튼**

`dgvCart_CellContentClick` → 누른 칸이 `colPlus`인지 `colMinus`인지 `e.ColumnIndex`로 구분 → 줄의 `Tag`에 붙여 둔 `CartLine`의 수량을 바꿈 → 0개가 되면 줄 삭제 ([KioskModels.cs:51](KioskModels.cs#L51))

## 직접 해 보기

- 메뉴에 "딸기라떼 5,500원"을 추가해 보기 (`MenuBoard` 목록에 한 줄)
- 결제 전에 "포장 / 매장" 선택 창 띄우기 (라디오버튼 2개짜리 대화상자)
- 장바구니가 비었을 때 표 대신 "메뉴를 골라 주세요" 라벨 보이기
- 영수증에 부가세(합계 ÷ 11) 줄 추가하기
