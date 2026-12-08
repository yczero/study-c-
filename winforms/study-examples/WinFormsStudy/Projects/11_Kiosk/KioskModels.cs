namespace WinFormsStudy.Projects
{
    // 메뉴판의 메뉴 하나. HasOptions = 담을 때 옵션 창(HOT/ICE, 크기, 샷)을 띄울지
    public record MenuEntry(string Category, string Name, int Price, string Emoji, bool HasOptions);

    // 고른 옵션. record라서 값이 같으면 같은 옵션으로 취급 → 장바구니에서 같은 줄로 합쳐짐
    public record CartOptions(bool Ice, bool Large, int ExtraShots)
    {
        public static readonly CartOptions None = new(false, false, 0);

        public int ExtraPrice => (Large ? 500 : 0) + ExtraShots * 500;

        public override string ToString()
        {
            var parts = new List<string> { Ice ? "ICE" : "HOT" };
            if (Large) parts.Add("라지");
            if (ExtraShots > 0) parts.Add($"샷+{ExtraShots}");
            return string.Join(", ", parts);
        }
    }

    // 장바구니 한 줄 = 메뉴 + 옵션 + 수량
    public class CartLine(MenuEntry item, CartOptions options)
    {
        public MenuEntry Item { get; } = item;
        public CartOptions Options { get; } = options;
        public int Quantity { get; set; } = 1;

        public int UnitPrice => Item.Price + Options.ExtraPrice;
        public int Amount => UnitPrice * Quantity;
        public string DisplayName => Item.HasOptions ? $"{Item.Name} ({Options})" : Item.Name;
    }

    // 장바구니 계산만 담당 (화면 코드 없음 → 화면 없이도 확인할 수 있음)
    public class Cart
    {
        readonly List<CartLine> _lines = [];

        public IReadOnlyList<CartLine> Lines => _lines;
        public int Total => _lines.Sum(l => l.Amount);

        // 같은 메뉴 + 같은 옵션이 이미 있으면 수량만 +1
        public void Add(MenuEntry item, CartOptions options)
        {
            var same = _lines.FirstOrDefault(l => l.Item == item && l.Options == options);
            if (same != null) same.Quantity++;
            else _lines.Add(new CartLine(item, options));
        }

        // +1 / -1. 0개가 되면 줄을 지움
        public void Change(CartLine line, int delta)
        {
            line.Quantity += delta;
            if (line.Quantity <= 0) _lines.Remove(line);
        }

        public void Clear() => _lines.Clear();
    }
}
