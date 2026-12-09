using System.ComponentModel;

namespace WinFormsStudy.Projects
{
    // O/X 문제. 큰 버튼 두 개처럼 보이지만 RadioButton(Appearance = Button)이라 하나만 눌린다.
    // 보기가 항상 2개라 코드로 만들 필요 없이 디자이너에서 배치했다.
    public partial class OxView : QuestionView
    {
        public OxView()
        {
            InitializeComponent();
        }

        // rdoO, rdoX가 같이 쓰는 이벤트.
        // 눌렸을 때 배경색은 디자이너의 FlatAppearance.CheckedBackColor가 알아서 바꿔 줌 → 여기서는 글자색만
        private void Ox_CheckedChanged(object? sender, EventArgs e)
        {
            var rb = (RadioButton)sender!;
            rb.ForeColor = rb.Checked ? Color.White : Color.DimGray;
            if (rb.Checked) OnAnswerChanged();
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override List<string> Answer
        {
            get => rdoO.Checked ? ["O"] : rdoX.Checked ? ["X"] : [];
            set
            {
                rdoO.Checked = value.Contains("O");
                rdoX.Checked = value.Contains("X");
            }
        }
    }
}
