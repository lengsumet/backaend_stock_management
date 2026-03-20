using System.Text.Json.Serialization;

namespace Stock_management.Model;

public class DiccountPromoMapping
{
    public int Id { get; set; }
    public int OrderListId { get; set; }
    public int DiccountPromoId { get; set; }

    [JsonIgnore]
    public OrderList OrderList { get; set; } = null!;
    public DiccountPromo DiccountPromo { get; set; } = null!;
}
