using Microsoft.EntityFrameworkCore;
using Stock_management.Model;

namespace Stock_management.BusinessFlow;

public record ProductWithStockDto(
    int Id,
    string ProductName,
    string ProductCode,
    decimal Price,
    bool IsDeleted,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    int TotalStock
);

public class ProductService(AppDbContext db)
{
    public Task<List<ProductWithStockDto>> GetAllAsync() =>
        db.Products
            .Where(p => !p.IsDeleted)
            .Select(p => new ProductWithStockDto(
                p.Id,
                p.ProductName,
                p.ProductCode,
                p.Price,
                p.IsDeleted,
                p.CreatedAt,
                p.UpdatedAt,
                db.Stocks.Where(s => s.ProductId == p.Id).Sum(s => (int?)s.CountProduct) ?? 0
            ))
            .ToListAsync();
}
