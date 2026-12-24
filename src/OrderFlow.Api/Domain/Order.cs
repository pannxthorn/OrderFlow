namespace OrderFlow.Api.Domain;

public enum OrderStatus { Pending, Confirmed, Shipped, Cancelled }

public class Order
{
    public Guid Id { get; private set; }
    public string CustomerName { get; private set; } = "";
    public OrderStatus Status { get; private set; }
    public List<OrderItem> Items { get; private set; } = [];

    public decimal Total => Items.Sum(i => i.Quantity * i.UnitPrice);
    public string? Note { get; private set; }

    private Order() { }

    public static Order Create(string customerName, IEnumerable<OrderItem> items, string? note = null) => new()
    {
        Id = Guid.CreateVersion7(),
        CustomerName = customerName,
        Status = OrderStatus.Pending,
        Items = items.ToList(),
        Note = note
    };

    public bool Cancel()
    {
        if (Status is OrderStatus.Confirmed or OrderStatus.Shipped)   // 1) สถานะไหนที่ห้ามยกเลิก
            return false;

        Status = OrderStatus.Cancelled;                // 2) เปลี่ยนเป็นอะไร
        return true;
    }
}

public class OrderItem(string productName, int quantity, decimal unitPrice)
{
    public int Id { get; private set; }
    public string ProductName { get; private set; } = productName;
    public int Quantity { get; private set; } = quantity;
    public decimal UnitPrice { get; private set; } = unitPrice;
}