using Microsoft.EntityFrameworkCore;
using Stock_management.Model;

namespace Stock_management.BusinessFlow;

public class DiscountPromoService(AppDbContext db)
{
    public Task<DiccountPromo?> GetByCodeAsync(string code) =>
        db.DiccountPromos.FirstOrDefaultAsync(p => p.Code == code && !p.IsDeleted);

    public async Task<(bool success, string? error)> ApplyToOrderListAsync(int orderListId, string promoCode)
    {
        OrderList? orderList = await db.OrderLists.FirstOrDefaultAsync(ol => ol.Id == orderListId);
        if (orderList is null) return (false, "OrderList not found");

        DiccountPromo? promo = await GetByCodeAsync(promoCode);
        if (promo is null) return (false, "Invalid promo code");

        bool alreadyApplied = await db.DiccountPromoMappings
            .AnyAsync(m => m.OrderListId == orderListId && m.DiccountPromoId == promo.Id);
        if (alreadyApplied) return (false, "Promo already applied to this item");

        db.DiccountPromoMappings.Add(new DiccountPromoMapping { OrderListId = orderListId, DiccountPromoId = promo.Id });
        await db.SaveChangesAsync();
        return (true, null);
    }
}
