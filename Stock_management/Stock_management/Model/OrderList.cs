using System.Text.Json.Serialization;

namespace Stock_management.Model;

public class OrderList
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Count { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ICollection<DiccountPromoMapping> DiccountPromos { get; set; } = new List<DiccountPromoMapping>();
}
