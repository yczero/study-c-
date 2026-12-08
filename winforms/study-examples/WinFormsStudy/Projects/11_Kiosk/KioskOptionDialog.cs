namespace WinFormsStudy.Projects
{
    // 메뉴를 담기 전에 HOT/ICE, 크기, 샷 추가를 고르는 창 (ShowDialog로 띄움)
    // 디자이너에서 볼 것: AcceptButton = btnOk, CancelButton = btnCancel, btnOk.DialogResult = OK
    public partial class KioskOptionDialog : Form
    {
        readonly MenuEntry _item = new("커피", "아메리카노", 4000, "☕", true);   // 디자이너 미리보기용 기본값

        public KioskOptionDialog()
        {
            InitializeComponent();
        }

        public KioskOptionDialog(MenuEntry item) : this()
        {
            _item = item;
            lblItem.Text = $"{item.Emoji} {item.Name}";
            nudShot.Enabled = lblShot.Enabled = item.Category == "커피";   // 샷 추가는 커피만
            UpdatePrice();
        }

        // 부모 창(KioskForm)이 OK를 받은 뒤 읽어 가는 값
        public CartOptions Options => new(rdoIce.Checked, rdoLarge.Checked, (int)nudShot.Value);

        // 라디오버튼 4개 + 샷 NumericUpDown이 같이 쓰는 이벤트
        private void Option_Changed(object? sender, EventArgs e) => UpdatePrice();

        void UpdatePrice() => lblPrice.Text = $"{_item.Price + Options.ExtraPrice:N0}원";
    }
}
