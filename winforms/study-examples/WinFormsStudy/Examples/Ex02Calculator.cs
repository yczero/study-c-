namespace WinFormsStudy.Examples
{
    // 02. 버튼 16개를 이벤트 메서드 4개로 처리하기
    // 핵심: 숫자 버튼 10개가 전부 Number_Click 하나에 연결되어 있다.
    //       누가 눌렸는지는 sender(이벤트를 보낸 컨트롤)로 알아낸다.
    // 디자이너에서 볼 것: 숫자 버튼 선택 → 속성 창 ⚡(이벤트) → Click = Number_Click
    public partial class Ex02Calculator : Form
    {
        decimal _first;          // 연산자 누르기 전 숫자
        string? _op;             // "+", "-", "×", "÷" 또는 null
        bool _startNew = true;   // 다음 숫자 입력이 화면을 새로 시작하는지

        public Ex02Calculator()
        {
            InitializeComponent();
        }

        private void Number_Click(object? sender, EventArgs e)
        {
            var button = (Button)sender!;   // 눌린 버튼
            string digit = button.Text;     // "7"

            if (_startNew || txtDisplay.Text == "0")
            {
                txtDisplay.Text = digit;
                _startNew = false;
            }
            else
            {
                txtDisplay.Text += digit;
            }
        }

        private void Operator_Click(object? sender, EventArgs e)
        {
            if (_op != null && !_startNew) Calculate();   // 3 + 4 + → 먼저 7로 계산
            _first = decimal.Parse(txtDisplay.Text);
            _op = ((Button)sender!).Text;
            _startNew = true;
        }

        private void btnEquals_Click(object? sender, EventArgs e)
        {
            Calculate();
            _op = null;
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            _first = 0;
            _op = null;
            _startNew = true;
        }

        void Calculate()
        {
            if (_op == null) return;
            decimal second = decimal.Parse(txtDisplay.Text);

            if (_op == "÷" && second == 0)
            {
                MessageBox.Show("0으로 나눌 수 없어요.", "계산기", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnClear_Click(null, EventArgs.Empty);
                return;
            }

            decimal result = _op switch
            {
                "+" => _first + second,
                "-" => _first - second,
                "×" => _first * second,
                "÷" => _first / second,
                _ => second,
            };
            txtDisplay.Text = result.ToString("0.##########");   // 소수점 뒤 쓸데없는 0 빼기
            _first = result;
            _startNew = true;
        }
    }
}
