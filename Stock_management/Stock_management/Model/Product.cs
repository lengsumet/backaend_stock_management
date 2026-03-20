using System.Text.Json.Serialization;

namespace Stock_management.Model;

public class Product
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public ICollection<OrderList> OrderLists { get; set; } = new List<OrderList>();
    [JsonIgnore]
    public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}
