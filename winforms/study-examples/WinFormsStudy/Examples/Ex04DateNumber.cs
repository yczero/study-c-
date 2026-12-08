namespace WinFormsStudy.Examples
{
    // 04. 날짜·숫자 입력: DateTimePicker, NumericUpDown, ProgressBar, TrackBar + 폼 Load 이벤트
    // 디자이너에서 볼 것: nudWeight의 DecimalPlaces = 1, Increment = 0.5
    //                     trkOpacity의 Minimum 30 / Maximum 100 / TickFrequency 10
    public partial class Ex04DateNumber : Form
    {
        public Ex04DateNumber()
        {
            InitializeComponent();
        }

        // Load: 창이 화면에 뜨기 직전 한 번. 처음 값을 채우기 좋은 곳
        private void Ex04DateNumber_Load(object? sender, EventArgs e)
        {
            dtpTarget.Value = DateTime.Today.AddDays(100);   // 기본: 100일 뒤
            UpdateDday();
            UpdateBmi();
        }

        private void dtpTarget_ValueChanged(object? sender, EventArgs e) => UpdateDday();

        private void Bmi_Changed(object? sender, EventArgs e) => UpdateBmi();   // 키·몸무게 둘 다 연결

        private void trkOpacity_Scroll(object? sender, EventArgs e)
        {
            Opacity = trkOpacity.Value / 100.0;   // Form.Opacity는 0.0 ~ 1.0
            lblOpacity.Text = $"{trkOpacity.Value}%";
        }

        void UpdateDday()
        {
            int days = (dtpTarget.Value.Date - DateTime.Today).Days;   // .Date = 시간 떼고 날짜만
            lblDday.Text = days switch
            {
                > 0 => $"D-{days}",
                0 => "D-DAY",
                _ => $"D+{-days}",
            };
        }

        void UpdateBmi()
        {
            decimal heightM = nudHeight.Value / 100;   // NumericUpDown.Value는 decimal
            decimal bmi = nudWeight.Value / (heightM * heightM);

            string level = bmi switch
            {
                < 18.5m => "저체중",
                < 23m => "정상",
                < 25m => "과체중",
                _ => "비만",
            };
            lblBmi.Text = $"BMI {bmi:0.0} · {level}";
            pgbBmi.Value = (int)Math.Min(bmi, pgbBmi.Maximum);   // Maximum(40)을 넘으면 오류라서 자르기
        }
    }
}
