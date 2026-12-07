using BudgetApp;

namespace BudgetApp.Tests;

public class LedgerTests
{
    static Entry E(int m, int d, EntryKind k, string cat, decimal amt) => new(new DateOnly(2026, m, d), k, cat, amt, "");

    static readonly List<Entry> Data =
    [
        E(12, 1, EntryKind.Income, "월급", 2_500_000),
        E(12, 3, EntryKind.Expense, "식비", 12_000),
        E(12, 3, EntryKind.Expense, "카페", 5_000),
        E(12, 10, EntryKind.Expense, "식비", 30_000),
        E(11, 30, EntryKind.Expense, "식비", 99_000), // 다른 달
    ];

    [Fact]
    public void Summary_SumsIncomeAndExpense()
    {
        var s = Ledger.Summary(Ledger.Month(Data, 2026, 12));
        Assert.Equal(2_500_000m, s.Income);
        Assert.Equal(47_000m, s.Expense);
        Assert.Equal(2_453_000m, s.Balance);
    }

    [Fact]
    public void Month_FiltersAndSortsDesc()
    {
        var m = Ledger.Month(Data, 2026, 12);
        Assert.Equal(4, m.Count);
        Assert.Equal(new DateOnly(2026, 12, 10), m[0].Date);
        Assert.Equal(new DateOnly(2026, 12, 1), m[^1].Date);
    }

    [Fact]
    public void ByCategory_ExpensesOnlyDesc()
    {
        var c = Ledger.ByCategory(Ledger.Month(Data, 2026, 12));
        Assert.Equal([("식비", 42_000m), ("카페", 5_000m)], c);
    }

    [Fact]
    public void Daily_LengthIsDaysInMonth()
    {
        var d = Ledger.Daily(Data, 2026, 12);
        Assert.Equal(31, d.Length);
        Assert.Equal(17_000m, d[2]);  // 3일
        Assert.Equal(0m, d[0]);       // 1일은 수입뿐
        Assert.Equal(28, Ledger.Daily(Data, 2026, 2).Length);
    }

    [Fact]
    public void Save_Load_RoundTrips()
    {
        var path = Path.Combine(Path.GetTempPath(), $"budget-{Guid.NewGuid()}.json");
        try
        {
            Store.Save(path, Data);
            Assert.Equal(Data, Store.Load(path));
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void Load_Missing_ReturnsNull() =>
        Assert.Null(Store.Load(Path.Combine(Path.GetTempPath(), $"nope-{Guid.NewGuid()}.json")));

    [Fact]
    public void Load_Corrupt_BacksUpAndReturnsEmpty()
    {
        var path = Path.Combine(Path.GetTempPath(), $"budget-{Guid.NewGuid()}.json");
        try
        {
            File.WriteAllText(path, "{ 깨진 파일");
            Assert.Empty(Store.Load(path)!);
            Assert.Equal("{ 깨진 파일", File.ReadAllText(path + ".bak"));
        }
        finally { File.Delete(path); File.Delete(path + ".bak"); }
    }

    [Fact]
    public void Sample_AllInMonth()
    {
        var s = Store.Sample(new DateOnly(2026, 12, 7));
        Assert.NotEmpty(s);
        Assert.All(s, e => Assert.Equal((2026, 12), (e.Date.Year, e.Date.Month)));
        Assert.All(s, e => Assert.True(e.Date.Day <= 7)); // 미래 날짜 없음
    }
}
