# Database Structure

## Tables Overview

| Table (DB) | EF Core Model | Description |
|------------|---------------|-------------|
| `order` | `Order` | ข้อมูลคำสั่งซื้อหลัก |
| `order_list` | `OrderList` | รายการสินค้าในคำสั่งซื้อ |
| `product` | `Product` | ข้อมูลสินค้า |
| `stock` | `Stock` | ข้อมูลสต็อกสินค้า |
| `order_diccount_promo` | `DiccountPromoMapping` | การใช้โปรโมชันในรายการสั่งซื้อ |
| `diccount_promo` | `DiccountPromo` | ข้อมูลโค้ดโปรโมชัน |

> ⚠️ **หมายเหตุ** — ตาราง mapping เปลี่ยนชื่อจาก `diccount_promo` เป็น `order_diccount_promo` เพื่อไม่ให้ชนกับตาราง master ใน EF Core

---

## Table Details

### `order` — `Order`
คำสั่งซื้อหลัก

| Column | Type | Constraint | Description |
|--------|------|------------|-------------|
| `id` | int | PK | รหัสคำสั่งซื้อ |
| `is_payment` | bool | | สถานะการชำระเงิน |
| `is_draft` | bool | | สถานะร่าง |
| `is_selled` | bool | | สถานะขายแล้ว |
| `created_at` | timestamp | | วันที่สร้าง |
| `updated_at` | timestamp | | วันที่อัปเดต |

---

### `order_list` — `OrderList`
รายการสินค้าในแต่ละคำสั่งซื้อ

| Column | Type | Constraint | Description |
|--------|------|------------|-------------|
| `id` | int | PK | รหัสรายการ |
| `order_id` | int | FK → order.id | รหัสคำสั่งซื้อ |
| `product_id` | int | FK → product.id | รหัสสินค้า |
| `count` | int | | จำนวน |
| `price` | decimal | | ราคา |
| `created_at` | timestamp | | วันที่สร้าง |
| `updated_at` | timestamp | | วันที่อัปเดต |

---

### `product` — `Product`
ข้อมูลสินค้า

| Column | Type | Constraint | Description |
|--------|------|------------|-------------|
| `id` | int | PK | รหัสสินค้า |
| `product_name` | varchar | | ชื่อสินค้า |
| `product_code` | varchar | | รหัสสินค้า |
| `price` | decimal | | ราคา |
| `is_deleted` | bool | | สถานะลบแล้ว (soft delete) |
| `created_at` | timestamp | | วันที่สร้าง |
| `updated_at` | timestamp | | วันที่อัปเดต |

---

### `stock` — `Stock`
ข้อมูลสต็อกสินค้า

| Column | Type | Constraint | Description |
|--------|------|------------|-------------|
| `id` | int | PK | รหัสสต็อก |
| `product_id` | int | FK → product.id | รหัสสินค้า |
| `count_product` | int | | จำนวนสินค้าในสต็อก |
| `type` | varchar | | ประเภทการเคลื่อนไหว |
| `created_at` | timestamp | | วันที่สร้าง |
| `updated_at` | timestamp | | วันที่อัปเดต |

---

### `order_diccount_promo` — `DiccountPromoMapping`
การใช้โปรโมชันในรายการสั่งซื้อ (mapping table)

| Column | Type | Constraint | Description |
|--------|------|------------|-------------|
| `id` | int | PK | รหัส |
| `order_list_id` | int | FK → order_list.id | รหัสรายการสั่งซื้อ |
| `diccount_promo_id` | int | FK → diccount_promo.id | รหัสโปรโมชัน |

---

### `diccount_promo` — `DiccountPromo`
ข้อมูลโค้ดส่วนลด (master table)

| Column | Type | Constraint | Description |
|--------|------|------------|-------------|
| `id` | int | PK | รหัสโปรโมชัน |
| `code` | varchar | | รหัสโค้ดส่วนลด |
| `percent` | decimal | | เปอร์เซ็นต์ส่วนลด |
| `is_deleted` | bool | | สถานะลบแล้ว (soft delete) |
| `created_at` | timestamp | | วันที่สร้าง |
| `updated_at` | timestamp | | วันที่อัปเดต |

---

## Relationships

```
order (1) ──────────────< (M) order_list
product (1) ────────────< (M) order_list
product (1) ────────────< (M) stock
order_list (1) ─────────< (M) order_diccount_promo
diccount_promo (1) ──────< (M) order_diccount_promo
```

---

## Entity Relationship Diagram (Text)

```
┌─────────────┐       ┌──────────────────┐       ┌─────────────────┐
│    order    │       │   order_list     │       │    product      │
│─────────────│       │──────────────────│       │─────────────────│
│ id (PK)     │──1:M──│ id (PK)          │──M:1──│ id (PK)         │
│ is_payment  │       │ order_id (FK)    │       │ product_name    │
│ is_draft    │       │ product_id (FK)  │       │ product_code    │
│ is_selled   │       │ count            │       │ price           │
│ created_at  │       │ price            │       │ is_deleted      │
│ updated_at  │       │ created_at       │       │ created_at      │
└─────────────┘       │ updated_at       │       │ updated_at      │
                      └──────────────────┘       └─────────────────┘
                               │                          │
                               │ 1:M                      │ 1:M
                               ▼                          ▼
                      ┌──────────────────┐       ┌─────────────────┐
                      │order_diccount_   │       │     stock       │
                      │    promo         │       │─────────────────│
                      │──────────────────│       │ id (PK)         │
                      │ id (PK)          │       │ product_id (FK) │
                      │ order_list_id(FK)│       │ count_product   │
                      │ diccount_promo_id│       │ type            │
                      └────────┬─────────┘       │ created_at      │
                               │                 │ updated_at      │
                               │ M:1             └─────────────────┘
                               ▼
                      ┌──────────────────┐
                      │ diccount_promo   │
                      │──────────────────│
                      │ id (PK)          │
                      │ code             │
                      │ percent          │
                      │ is_deleted       │
                      │ created_at       │
                      │ updated_at       │
                      └──────────────────┘
```

---

## EF Core Implementation

### Models

```csharp
public class Order
{
    public int Id { get; set; }
    public bool IsPayment { get; set; }
    public bool IsDraft { get; set; }
    public bool IsSelled { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<OrderList> OrderLists { get; set; } = new List<OrderList>();
}

public class OrderList
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public int Count { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ICollection<DiccountPromoMapping> DiccountPromos { get; set; } = new List<DiccountPromoMapping>();
}

public class Product
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<OrderList> OrderLists { get; set; } = new List<OrderList>();
    public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}

public class Stock
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int CountProduct { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public Product Product { get; set; } = null!;
}

public class DiccountPromoMapping
{
    public int Id { get; set; }
    public int OrderListId { get; set; }
    public int DiccountPromoId { get; set; }
    public OrderList OrderList { get; set; } = null!;
    public DiccountPromo DiccountPromo { get; set; } = null!;
}

public class DiccountPromo
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public decimal Percent { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<DiccountPromoMapping> DiccountPromoMappings { get; set; } = new List<DiccountPromoMapping>();
}
```

### AppDbContext (Fluent API)

```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderList> OrderLists { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Stock> Stocks { get; set; }
    public DbSet<DiccountPromoMapping> DiccountPromoMappings { get; set; }
    public DbSet<DiccountPromo> DiccountPromos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(e =>
        {
            e.ToTable("order");
            e.Property(x => x.IsPayment).HasColumnName("is_payment");
            e.Property(x => x.IsDraft).HasColumnName("is_draft");
            e.Property(x => x.IsSelled).HasColumnName("is_selled");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<OrderList>(e =>
        {
            e.ToTable("order_list");
            e.Property(x => x.OrderId).HasColumnName("order_id");
            e.Property(x => x.ProductId).HasColumnName("product_id");
            e.Property(x => x.Price).HasColumnName("price").HasColumnType("decimal(18,2)");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.HasOne(x => x.Order).WithMany(x => x.OrderLists).HasForeignKey(x => x.OrderId);
            e.HasOne(x => x.Product).WithMany(x => x.OrderLists).HasForeignKey(x => x.ProductId);
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.ToTable("product");
            e.Property(x => x.ProductName).HasColumnName("product_name").HasMaxLength(255);
            e.Property(x => x.ProductCode).HasColumnName("product_code").HasMaxLength(100);
            e.Property(x => x.Price).HasColumnName("price").HasColumnType("decimal(18,2)");
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<Stock>(e =>
        {
            e.ToTable("stock");
            e.Property(x => x.ProductId).HasColumnName("product_id");
            e.Property(x => x.CountProduct).HasColumnName("count_product");
            e.Property(x => x.Type).HasColumnName("type").HasMaxLength(50);
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
            e.HasOne(x => x.Product).WithMany(x => x.Stocks).HasForeignKey(x => x.ProductId);
        });

        modelBuilder.Entity<DiccountPromoMapping>(e =>
        {
            e.ToTable("order_diccount_promo");
            e.Property(x => x.OrderListId).HasColumnName("order_list_id");
            e.Property(x => x.DiccountPromoId).HasColumnName("diccount_promo_id");
            e.HasOne(x => x.OrderList).WithMany(x => x.DiccountPromos).HasForeignKey(x => x.OrderListId);
            e.HasOne(x => x.DiccountPromo).WithMany(x => x.DiccountPromoMappings).HasForeignKey(x => x.DiccountPromoId);
        });

        modelBuilder.Entity<DiccountPromo>(e =>
        {
            e.ToTable("diccount_promo");
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(100);
            e.Property(x => x.Percent).HasColumnName("percent").HasColumnType("decimal(5,2)");
            e.Property(x => x.IsDeleted).HasColumnName("is_deleted");
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        });
    }
}
```

### Migration

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### ตัวอย่างการใช้งาน

```csharp
// ดึง order พร้อม order_list และ product
var orders = await _context.Orders
    .Include(o => o.OrderLists)
        .ThenInclude(ol => ol.Product)
    .Include(o => o.OrderLists)
        .ThenInclude(ol => ol.DiccountPromos)
            .ThenInclude(dp => dp.DiccountPromo)
    .Where(o => !o.IsDraft)
    .ToListAsync();

// ดึง product ที่ยังไม่ถูกลบ
var products = await _context.Products
    .Where(p => !p.IsDeleted)
    .ToListAsync();

// ดึง stock ของ product
var stock = await _context.Stocks
    .Where(s => s.ProductId == productId)
    .ToListAsync();
```
