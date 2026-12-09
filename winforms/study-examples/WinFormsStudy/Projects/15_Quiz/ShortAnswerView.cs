using System.ComponentModel;

namespace WinFormsStudy.Projects
{
    // 단답형. 글자를 칠 때마다(TextChanged) 답이 바뀌었다고 알린다.
    public partial class ShortAnswerView : QuestionView
    {
        public ShortAnswerView()
        {
            InitializeComponent();
        }

        private void txtAnswer_TextChanged(object? sender, EventArgs e) => OnAnswerChanged();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override List<string> Answer
        {
            get => string.IsNullOrWhiteSpace(txtAnswer.Text) ? [] : [txtAnswer.Text.Trim()];
            set => txtAnswer.Text = value.FirstOrDefault() ?? "";
        }
    }
}
