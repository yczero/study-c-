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

    // 파일 없음 → null (첫 실행 = 빈 가계부), 깨짐 → .bak로 보존하고 빈 목록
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

}
