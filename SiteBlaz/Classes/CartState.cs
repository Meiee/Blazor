namespace SiteBlaz;

public sealed class CartState
{
    private readonly List<CartLine> _items = new();
    public IReadOnlyList<CartLine> Items => _items;
    public int TotalQuantity => _items.Sum(x => x.Quantity);
    public decimal Total => _items.Sum(x => x.Price * x.Quantity);

    public void Add(Coffees coffee)
    {
        var item = _items.FirstOrDefault(x => x.Id == coffee.ID);
        if (item is null)
            _items.Add(new CartLine(coffee.ID, coffee.Name, coffee.Price, coffee.Image));
        else
            Increase(item.Id);
    }

    public void Increase(int id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item is not null && item.Quantity < 99) item.Quantity++;
    }

    public void Decrease(int id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item is null) return;
        if (item.Quantity == 1) Remove(id);
        else item.Quantity--;
    }

    public void Remove(int id) => _items.RemoveAll(x => x.Id == id);
    public void Clear() => _items.Clear();
}

public sealed record CartLine(int Id, string Name, decimal Price, string Image)
{
    public int Quantity { get; set; } = 1;
}
