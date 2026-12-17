namespace WinFormsStudy.Projects
{
    // 커피를 누르면 뜨는 옵션 창: 사이즈 · 샷 추가 · 수량. 확인을 누르면 DialogResult.OK
    public partial class CafeOptionDialog : Form
    {
        readonly CafeMenuItem _menu;

        public CafeOptionDialog(CafeMenuItem menu)
        {
            _menu = menu;            // InitializeComponent 안에서 이미 Option_Changed가 불려서 먼저 넣어 둠
            InitializeComponent();
            lblName.Text = menu.Name;
            Text = $"{menu.Name} 옵션";
            UpdatePrice();
        }

        public string ChosenSize => rdoLarge.Checked ? "L" : "R";
        public int Shots => (int)nudShots.Value;
        public int Qty => (int)nudQty.Value;

        // 라디오 · 숫자를 바꿀 때마다 금액을 다시 보여 준다 (이벤트 하나를 네 컨트롤이 같이 씀)
        private void Option_Changed(object? sender, EventArgs e) => UpdatePrice();

        void UpdatePrice()
        {
            var line = new CafeCartLine(_menu, ChosenSize, Shots, Qty);
            lblPrice.Text = $"{line.UnitPrice:N0}원 × {Qty} = {line.Total:N0}원";
        }
    }
}
