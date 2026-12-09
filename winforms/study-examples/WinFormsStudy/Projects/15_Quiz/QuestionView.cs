using System.ComponentModel;

namespace WinFormsStudy.Projects
{
    // 문제 유형별 UserControl(ChoiceView, OxView, ShortAnswerView)이 같이 물려받는 부모 클래스.
    // 시험 화면은 "어떤 유형인지" 몰라도 이 클래스에 있는 것(ShowQuestion, Answer, AnswerChanged)만 쓰면 된다.
    public class QuestionView : UserControl
    {
        // 내가 만든 이벤트: 답이 바뀌면 시험 화면에 알려 줌 (시험 화면은 번호 버튼 색을 바꿈)
        public event EventHandler? AnswerChanged;

        protected void OnAnswerChanged() => AnswerChanged?.Invoke(this, EventArgs.Empty);

        // 문제를 받아서 화면을 꾸밈 (자식 클래스가 override)
        public virtual void ShowQuestion(Question question) { }

        // 지금 고른 답. 다른 문제에 갔다가 돌아오면 set으로 되돌려 놓음
        // (Browsable/DesignerSerializationVisibility: 디자이너 속성 창과 Designer.cs에 이 속성이 나오지 않게)
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual List<string> Answer { get; set; } = [];

        // 문제 유형에 맞는 컨트롤을 만들어 줌
        public static QuestionView Create(Question question)
        {
            QuestionView view = question.Type switch
            {
                QuestionType.OX => new OxView(),
                QuestionType.Short => new ShortAnswerView(),
                _ => new ChoiceView(),   // Choice, Multi
            };
            view.ShowQuestion(question);
            return view;
        }
    }
}
