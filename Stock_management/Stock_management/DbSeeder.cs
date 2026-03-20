using Microsoft.EntityFrameworkCore;
using Stock_management.Model;

namespace Stock_management;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        // รัน migration ถ้ายังไม่ได้รัน
        await db.Database.MigrateAsync();

        // ถ้ามี product อยู่แล้วไม่ต้อง seed ซ้ำ
        if (await db.Products.AnyAsync()) return;

        // --- Products (เหมือน mock frontend) ---
        var products = new List<Product>
        {
            new() { ProductName = "สินค้า A", ProductCode = "PRD-001", Price = 100 },
            new() { ProductName = "สินค้า B", ProductCode = "PRD-002", Price = 250 },
            new() { ProductName = "สินค้า C", ProductCode = "PRD-003", Price = 80  },
            new() { ProductName = "สินค้า D", ProductCode = "PRD-004", Price = 320 },
            new() { ProductName = "สินค้า E", ProductCode = "PRD-005", Price = 150 },
            new() { ProductName = "สินค้า F", ProductCode = "PRD-006", Price = 60  },
        };
        db.Products.AddRange(products);
        await db.SaveChangesAsync();

        // --- Stock (สินค้าละ 50 ชิ้น) ---
        var stocks = products.Select(p => new Stock
        {
            ProductId = p.Id,
            CountProduct = 50,
            Unit = "ชิ้น"
        });
        db.Stocks.AddRange(stocks);

        // --- Discount Promos ---
        db.DiccountPromos.AddRange(
            new DiccountPromo { Code = "SAVE10", Percent = 10 },
            new DiccountPromo { Code = "SAVE20", Percent = 20 },
            new DiccountPromo { Code = "HALF50", Percent = 50 }
        );

        await db.SaveChangesAsync();
    }
}
