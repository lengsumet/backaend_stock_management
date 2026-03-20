using Microsoft.EntityFrameworkCore;
using Stock_management.Model;

namespace Stock_management.BusinessFlow;

public class OrderService(AppDbContext db, StockService stockService)
{
    public async Task<(Order? order, string? error)> CreateAsync(List<(int ProductId, int Count)> items)
    {
        Order order = new() { IsDraft = true };

        foreach ((int productId, int count) in items)
        {
            Product? product = await db.Products.FirstOrDefaultAsync(p => p.Id == productId && !p.IsDeleted);
            if (product is null) return (null, $"Product {productId} not found");

            order.OrderLists.Add(new OrderList { ProductId = productId, Count = count, Price = product.Price });
        }

        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return (order, null);
    }

    public async Task<(Order? order, string? error)> ConfirmAsync(int id)
    {
        Order? order = await db.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return (null, "not_found");
        if (!order.IsDraft) return (null, "Order is already confirmed");

        order.IsDraft = false;
        order.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return (order, null);
    }

    public async Task<(Order? order, string? error)> PayAsync(int id)
    {
        Order? order = await db.Orders.Include(o => o.OrderLists).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return (null, "not_found");
        if (order.IsDraft) return (null, "Cannot pay a draft order");
        if (order.IsPayment) return (null, "Order is already paid");

        string? stockError = await stockService.DeductAsync(order.OrderLists);
        if (stockError is not null) return (null, stockError);

        order.IsPayment = true;
        order.IsSelled = true;
        order.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return (order, null);
    }
}
