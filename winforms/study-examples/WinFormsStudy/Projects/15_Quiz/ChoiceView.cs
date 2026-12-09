using System.ComponentModel;

namespace WinFormsStudy.Projects
{
    // 객관식(하나 고르기)과 여러 개 고르기.
    // 보기 개수가 문제마다 달라서, 보기 컨트롤은 디자이너가 아니라 코드(ShowQuestion)에서 만든다.
    //   하나 고르기   → RadioButton (같은 패널 안에서 하나만 선택됨)
    //   여러 개 고르기 → CheckBox
    public partial class ChoiceView : QuestionView
    {
        public ChoiceView()
        {
            InitializeComponent();
        }

        public override void ShowQuestion(Question question)
        {
            bool multi = question.Type == QuestionType.Multi;
            lblHint.Text = multi ? "해당하는 것을 모두 고르세요" : "하나만 고르세요";

            flpChoices.Controls.Clear();
            for (int i = 0; i < question.Choices.Count; i++)
            {
                ButtonBase box = multi ? new CheckBox() : new RadioButton();
                box.Text = $"{"①②③④⑤⑥⑦⑧⑨"[Math.Min(i, 8)]}  {question.Choices[i]}";
                box.Tag = question.Choices[i];          // 채점할 때는 번호 말고 보기 글자를 씀 (보기를 섞어도 맞게)
                box.AutoSize = true;
                box.Margin = new Padding(8, 6, 8, 6);
                if (box is CheckBox cb) cb.CheckedChanged += Box_CheckedChanged;
                if (box is RadioButton rb) rb.CheckedChanged += Box_CheckedChanged;
                flpChoices.Controls.Add(box);
            }
        }

        private void Box_CheckedChanged(object? sender, EventArgs e)
        {
            // 라디오버튼은 하나를 고르면 "켜진 것"과 "꺼진 것" 두 번 이벤트가 옴 → 켜진 쪽에서만 알림
            if (sender is RadioButton { Checked: false }) return;
            OnAnswerChanged();
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override List<string> Answer
        {
            get => flpChoices.Controls.Cast<Control>()
                       .Where(IsChecked)
                       .Select(c => (string)c.Tag!)
                       .ToList();
            set
            {
                foreach (Control c in flpChoices.Controls)
                {
                    bool on = value.Contains((string)c.Tag!);
                    if (c is CheckBox cb) cb.Checked = on;
                    if (c is RadioButton rb) rb.Checked = on;
                }
            }
        }

        static bool IsChecked(Control c) => c is CheckBox { Checked: true } or RadioButton { Checked: true };
    }
}
