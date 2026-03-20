using Microsoft.EntityFrameworkCore;
using Stock_management.Model;

namespace Stock_management;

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
            e.Property(x => x.Unit).HasColumnName("unit").HasMaxLength(50);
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
