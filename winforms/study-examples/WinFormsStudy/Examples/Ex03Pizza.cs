namespace WinFormsStudy.Examples
{
    // ListBox에 넣을 주문 한 건. ListBox는 항목의 ToString() 결과를 화면에 보여 준다.
    public record PizzaOrder(string Description, int Price)
    {
        public override string ToString() => $"{Description} — {Price:N0}원";
    }

    // 03. 선택 컨트롤: RadioButton(하나만), CheckBox(여러 개), ComboBox(목록), ListBox(담은 목록)
    // 디자이너에서 볼 것: RadioButton 3개가 같은 GroupBox 안에 있어서 하나만 선택됨
    //                     cboDough → 속성 Items (...) 버튼 → 목록 편집
    public partial class Ex03Pizza : Form
    {
        public Ex03Pizza()
        {
            InitializeComponent();
            cboDough.SelectedIndex = 0;   // 처음엔 "오리지널" 선택 (이때 Option_Changed도 실행됨)
        }

        // 크기·토핑·도우 컨트롤 9개가 전부 이 메서드 하나에 연결되어 있다
        private void Option_Changed(object? sender, EventArgs e)
        {
            lblPrice.Text = $"가격: {CurrentPrice():N0}원";
        }

        int CurrentPrice()
        {
            int price = rdoSmall.Checked ? 12000 : rdoMedium.Checked ? 15000 : 18000;
            if (chkCheese.Checked) price += 2000;
            if (chkPepperoni.Checked) price += 2500;
            if (chkMushroom.Checked) price += 1500;
            if (chkOlive.Checked) price += 1000;
            if (cboDough.SelectedIndex == 2) price += 3000;   // 치즈 크러스트
            return price;
        }

        string CurrentDescription()
        {
            string size = rdoSmall.Checked ? "S" : rdoMedium.Checked ? "M" : "L";
            string dough = cboDough.SelectedIndex == 2 ? "치즈 크러스트" : (string)cboDough.SelectedItem!;

            // 체크된 CheckBox만 골라서 "치즈, 버섯"처럼 잇기
            var toppings = new[] { chkCheese, chkPepperoni, chkMushroom, chkOlive }
                .Where(c => c.Checked)
                .Select(c => c.Text.Split(' ')[0]);   // "치즈 추가 +2,000" → "치즈"
            string toppingText = toppings.Any() ? string.Join(", ", toppings) : "토핑 없음";

            return $"{size} · {dough} · {toppingText}";
        }

        private void btnOrder_Click(object? sender, EventArgs e)
        {
            lstOrders.Items.Add(new PizzaOrder(CurrentDescription(), CurrentPrice()));
            UpdateTotal();
        }

        private void btnRemove_Click(object? sender, EventArgs e)
        {
            if (lstOrders.SelectedIndex >= 0)
            {
                lstOrders.Items.RemoveAt(lstOrders.SelectedIndex);
                UpdateTotal();
            }
        }

        // 선택한 항목이 있을 때만 삭제 버튼 켜기
        private void lstOrders_SelectedIndexChanged(object? sender, EventArgs e)
        {
            btnRemove.Enabled = lstOrders.SelectedIndex >= 0;
        }

        void UpdateTotal()
        {
            int total = lstOrders.Items.Cast<PizzaOrder>().Sum(o => o.Price);
            lblTotal.Text = $"합계 {total:N0}원 ({lstOrders.Items.Count}판)";
        }
    }
}
