using Microsoft.EntityFrameworkCore;
using Stock_management.Model;

namespace Stock_management.BusinessFlow;

public class StockService(AppDbContext db)
{
    public Task<int> GetTotalAsync(int productId) =>
        db.Stocks.Where(s => s.ProductId == productId).SumAsync(s => (int?)s.CountProduct)
            .ContinueWith(t => t.Result ?? 0);

    public async Task<string?> DeductAsync(IEnumerable<OrderList> items)
    {
        foreach (OrderList item in items)
        {
            int current = await GetTotalAsync(item.ProductId);
            if (current < item.Count)
            {
                Product? product = await db.Products.FindAsync(item.ProductId);
                return $"สินค้า '{product?.ProductName ?? item.ProductId.ToString()}' มีสต็อกไม่เพียงพอ (มี {current}, ต้องการ {item.Count})";
            }

            string unit = await db.Stocks
                .Where(s => s.ProductId == item.ProductId)
                .OrderByDescending(s => s.CreatedAt)
                .Select(s => s.Unit)
                .FirstOrDefaultAsync() ?? "";

            db.Stocks.Add(new Stock { ProductId = item.ProductId, CountProduct = -item.Count, Unit = unit });
        }
        return null;
    }
}
