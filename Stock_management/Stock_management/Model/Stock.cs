namespace Stock_management.Model;

public class Stock
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int CountProduct { get; set; }
    public string Unit { get; set; } = string.Empty;   // หน่วยนับ เช่น ชิ้น อัน กล่อง
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public Product Product { get; set; } = null!;
}
