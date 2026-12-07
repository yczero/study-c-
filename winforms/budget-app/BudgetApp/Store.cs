using System.Text.Json;
using System.Text.Json.Serialization;

namespace BudgetApp;

// data.json 저장/불러오기
public static class Store
{
    public static string Folder { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BudgetApp");
    public static string DefaultPath { get; } = Path.Combine(Folder, "data.json");

    static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }, // Kind를 0/1 대신 "Expense"/"Income"으로
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // 한글 그대로 저장
    };

    // 파일 없음 → null (첫 실행), 깨짐 → .bak로 보존하고 빈 목록
    public static List<Entry>? Load(string path)
    {
        if (!File.Exists(path)) return null;
        try
        {
            return JsonSerializer.Deserialize<List<Entry>>(File.ReadAllText(path), Options) ?? [];
        }
        catch (JsonException)
        {
            File.Copy(path, path + ".bak", overwrite: true); // 다음 저장이 덮어쓰기 전에 원본 보관
            return [];
        }
    }

    public static void Save(string path, IEnumerable<Entry> entries)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(entries, Options));
    }

    // 첫 실행용 이번 달 샘플 (오늘까지만)
    public static List<Entry> Sample(DateOnly today)
    {
        (int Day, EntryKind Kind, string Cat, decimal Amt, string Memo)[] rows =
        [
            (1, EntryKind.Income, "월급", 2_800_000, "12월 월급"),
            (1, EntryKind.Expense, "주거", 550_000, "월세"),
            (2, EntryKind.Expense, "통신", 55_000, "휴대폰 요금"),
            (3, EntryKind.Expense, "식비", 9_500, "점심 김치찌개"),
            (3, EntryKind.Expense, "카페", 4_800, "아메리카노"),
            (5, EntryKind.Expense, "교통", 60_000, "교통카드 충전"),
            (8, EntryKind.Expense, "쇼핑", 39_000, "겨울 장갑"),
            (12, EntryKind.Expense, "문화", 15_000, "영화"),
            (15, EntryKind.Income, "부수입", 120_000, "중고 판매"),
            (18, EntryKind.Expense, "식비", 32_000, "친구랑 저녁"),
            (22, EntryKind.Expense, "카페", 6_200, "라떼"),
            (25, EntryKind.Expense, "식비", 48_000, "장보기"),
        ];
        return rows.Where(r => r.Day <= today.Day)
                   .Select(r => new Entry(new DateOnly(today.Year, today.Month, r.Day), r.Kind, r.Cat, r.Amt, r.Memo))
                   .ToList();
    }
}
