namespace BudgetApp;

public enum EntryKind { Expense, Income }

// 가계부 한 줄. DataGridView가 이 속성 이름(Date, Category...)으로 칸을 연결한다.
public record Entry(DateOnly Date, EntryKind Kind, string Category, decimal Amount, string Memo);

public static class Categories
{
    public static readonly string[] Expense = ["식비", "카페", "교통", "쇼핑", "주거", "통신", "문화", "기타"];
    public static readonly string[] Income = ["월급", "용돈", "부수입", "기타"];
}
