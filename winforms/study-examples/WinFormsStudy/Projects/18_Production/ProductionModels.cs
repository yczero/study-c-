namespace WinFormsStudy.Projects
{
    public enum LineState { Running, Stopped }        // 가동, 정지(설비 점검)
    public enum AlertLevel { Normal, Warning, Danger }  // 정상(초록), 주의(노랑), 위험(빨강)

    // 생산 라인 하나
    public class ProductionLine
    {
        public required string Name { get; init; }
        public required string Product { get; init; }
        public required int TargetPerHour { get; init; }
        public double DefectChance { get; init; } = 0.01;   // 한 개를 만들 때 불량이 날 확률

        public int[] Hourly { get; } = new int[ProductionService.Hours];          // 시간대별 생산 (08시, 09시, …)
        public int[] HourlyDefects { get; } = new int[ProductionService.Hours];   // 시간대별 불량
        public LineState State { get; set; }
        public int StopMinutesLeft { get; set; }

        public int Produced => Hourly.Sum();
        public int Defects => HourlyDefects.Sum();

        // 지금까지(minutes분 동안)의 목표
        public int TargetUntil(int minutes) => TargetPerHour * minutes / 60;
        public double Achievement(int minutes) => minutes == 0 ? 0 : Produced * 100.0 / TargetUntil(minutes);
        public double DefectRate => Produced == 0 ? 0 : Defects * 100.0 / Produced;
    }

    // 규칙 + 모의 생산 (화면 코드 없음)
    public static class ProductionService
    {
        public const int StartHour = 8, EndHour = 17, Hours = EndHour - StartHour;   // 08:00 ~ 17:00, 9시간
        public const int TickMinutes = 10;                                           // 한 번 진행 = 10분
        public const int DayMinutes = Hours * 60;

        public static List<ProductionLine> NewLines() =>
        [
            new() { Name = "1라인", Product = "브래킷 A", TargetPerHour = 120 },
            new() { Name = "2라인", Product = "커버 B", TargetPerHour = 90 },
            new() { Name = "3라인", Product = "샤프트 C", TargetPerHour = 60, DefectChance = 0.03 },   // 불량이 잦은 라인
            new() { Name = "4라인", Product = "하우징 D", TargetPerHour = 75 },
        ];

        public static string ClockText(int minutes) => $"{StartHour + minutes / 60:00}:{minutes % 60:00}";

        // 경고 단계: 정지·달성률 70% 미만·불량률 3% 이상 = 위험, 달성률 90% 미만·불량률 1.5% 이상 = 주의
        // 시작하고 30분 동안은 숫자가 작아서 흔들리니까 판단하지 않음
        public static AlertLevel Level(ProductionLine line, int minutes)
        {
            if (line.State == LineState.Stopped) return AlertLevel.Danger;
            if (minutes < 30) return AlertLevel.Normal;
            double rate = line.Achievement(minutes);
            if (rate < 70 || line.DefectRate >= 3) return AlertLevel.Danger;
            if (rate < 90 || line.DefectRate >= 1.5) return AlertLevel.Warning;
            return AlertLevel.Normal;
        }

        public static string LevelText(AlertLevel level) => level switch
        {
            AlertLevel.Danger => "위험",
            AlertLevel.Warning => "주의",
            _ => "정상",
        };

        // minutes분부터 10분 동안 생산. 일어난 일(정지, 재가동)을 글로 돌려줌
        public static List<string> Step(List<ProductionLine> lines, int minutes, Random random)
        {
            var events = new List<string>();
            int hour = minutes / 60;
            foreach (var line in lines)
            {
                if (line.State == LineState.Stopped)
                {
                    line.StopMinutesLeft -= TickMinutes;
                    if (line.StopMinutesLeft > 0) continue;
                    line.State = LineState.Running;
                    events.Add($"{line.Name} 재가동");
                }
                else if (random.NextDouble() < 0.02)   // 10분마다 2% 확률로 설비 점검
                {
                    line.State = LineState.Stopped;
                    line.StopMinutesLeft = random.Next(3, 7) * TickMinutes;   // 30~60분
                    events.Add($"{line.Name} 정지 (설비 점검 {line.StopMinutesLeft}분)");
                    continue;
                }

                // 10분 몫 = 시간당 목표 ÷ 6, 그날그날 75%~115%로 흔들림
                int made = (int)Math.Round(line.TargetPerHour / 6.0 * (0.75 + random.NextDouble() * 0.4));
                int bad = Enumerable.Range(0, made).Count(_ => random.NextDouble() < line.DefectChance);
                line.Hourly[hour] += made;
                line.HourlyDefects[hour] += bad;
            }
            return events;
        }
    }
}
