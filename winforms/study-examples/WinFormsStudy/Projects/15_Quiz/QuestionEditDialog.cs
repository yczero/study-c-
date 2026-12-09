namespace WinFormsStudy.Projects
{
    // 문제 추가 · 수정 창
    //
    //   유형(cboType)에 따라 정답 입력 칸이 바뀜 — 패널 3개를 같은 자리에 겹쳐 두고 하나만 Visible
    //     객관식 · 여러 개 고르기 → pnlChoices (보기 표 + 정답 체크)
    //     O/X                    → pnlOx
    //     단답형                  → pnlShort (인정할 답을 한 줄에 하나씩)
    //   [저장] → 화면 값으로 Question을 만들고 QuizService.Validate로 검사 → 문제가 있으면 ErrorProvider
    public partial class QuestionEditDialog : Form
    {
        // 저장을 누르고 검사를 통과하면 채워짐
        public Question? Result { get; private set; }

        public QuestionEditDialog(Question? editing, List<string> subjects, string? defaultSubject)
        {
            InitializeComponent();
            cboSubject.Items.AddRange([.. subjects]);
            foreach (QuestionType type in Enum.GetValues<QuestionType>())
                cboType.Items.Add(QuizService.TypeName(type));   // 항목 순서 = enum 순서 → SelectedIndex로 바로 바꿀 수 있음

            if (editing is null)
            {
                Text = "문제 추가";
                cboSubject.Text = defaultSubject ?? subjects.FirstOrDefault() ?? "";
                cboType.SelectedIndex = 0;
                return;
            }

            Text = $"{editing.Id}번 문제 수정";
            cboSubject.Text = editing.Subject;
            cboType.SelectedIndex = (int)editing.Type;
            txtText.Text = editing.Text;
            txtExplain.Text = editing.Explain;
            foreach (string choice in editing.Choices)
                dgvChoices.Rows.Add(choice, editing.Answers.Contains(choice));
            rdoAnswerO.Checked = editing.Answers.Contains("O");
            rdoAnswerX.Checked = editing.Answers.Contains("X");
            if (editing.Type == QuestionType.Short)
                txtShortAnswers.Lines = [.. editing.Answers];
        }

        QuestionType SelectedType => (QuestionType)cboType.SelectedIndex;

        // 유형을 바꾸면 그 유형의 정답 칸만 보이게
        private void cboType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            pnlChoices.Visible = SelectedType is QuestionType.Choice or QuestionType.Multi;
            pnlOx.Visible = SelectedType == QuestionType.OX;
            pnlShort.Visible = SelectedType == QuestionType.Short;
        }

        // 화면에 입력한 값으로 Question 만들기
        Question BuildQuestion()
        {
            dgvChoices.EndEdit();   // 표에서 입력 중인 칸이 있으면 값을 확정
            var q = new Question
            {
                Subject = cboSubject.Text.Trim(),
                Type = SelectedType,
                Text = txtText.Text.Trim(),
                Explain = txtExplain.Text.Trim(),
            };

            switch (q.Type)
            {
                case QuestionType.Choice or QuestionType.Multi:
                    foreach (DataGridViewRow row in dgvChoices.Rows)
                    {
                        if (row.IsNewRow) continue;   // 맨 아래 "새 줄 입력" 칸
                        string text = row.Cells[colChoice.Index].Value?.ToString()?.Trim() ?? "";
                        if (text == "") continue;
                        q.Choices.Add(text);
                        if (row.Cells[colCorrect.Index].Value is true) q.Answers.Add(text);
                    }
                    break;
                case QuestionType.OX:
                    if (rdoAnswerO.Checked) q.Answers.Add("O");
                    if (rdoAnswerX.Checked) q.Answers.Add("X");
                    break;
                case QuestionType.Short:
                    q.Answers.AddRange(txtShortAnswers.Lines.Select(l => l.Trim()).Where(l => l != "").Distinct());
                    break;
            }
            return q;
        }

        private void btnOk_Click(object? sender, EventArgs e)
        {
            errorProvider1.Clear();
            Question q = BuildQuestion();
            string? error = QuizService.Validate(q);
            if (error is not null)
            {
                // 어느 칸이 문제인지 골라서 그 옆에 빨간 느낌표
                Control target = q.Subject == "" ? cboSubject
                               : q.Text == "" ? txtText
                               : pnlChoices.Visible ? pnlChoices : pnlOx.Visible ? pnlOx : pnlShort;
                errorProvider1.SetError(target, error);
                lblError.Text = error;
                return;
            }
            Result = q;
            DialogResult = DialogResult.OK;
        }
    }
}
