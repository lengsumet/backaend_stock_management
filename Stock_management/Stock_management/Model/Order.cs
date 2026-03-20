namespace Stock_management.Model;

public class Order
{
    public int Id { get; set; }
    public bool IsPayment { get; set; }
    public bool IsDraft { get; set; }
    public bool IsSelled { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }
    public ICollection<OrderList> OrderLists { get; set; } = new List<OrderList>();
}
