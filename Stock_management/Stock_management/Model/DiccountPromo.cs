using System.Text.Json.Serialization;

namespace Stock_management.Model;

public class DiccountPromo
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal Percent { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public ICollection<DiccountPromoMapping> DiccountPromoMappings { get; set; } = new List<DiccountPromoMapping>();
}
