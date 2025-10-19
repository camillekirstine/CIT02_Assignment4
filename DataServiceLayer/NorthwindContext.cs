using Microsoft.EntityFrameworkCore;

namespace DataServiceLayer;

public class NorthwindContext : DbContext
{
    public NorthwindContext(DbContextOptions<NorthwindContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetails> OrderDetails => Set<OrderDetails>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        /* ------------------------- CATEGORY ------------------------- */
        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("categoryid").ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasColumnName("categoryname");
            entity.Property(e => e.Description).HasColumnName("description");
        });

        /* ------------------------- PRODUCT ------------------------- */
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("productid").ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasColumnName("productname");
            entity.Property(e => e.UnitPrice).HasColumnName("unitprice");
            entity.Property(e => e.QuantityPerUnit).HasColumnName("quantityperunit");
            entity.Property(e => e.UnitsInStock).HasColumnName("unitsinstock");
            entity.Property(e => e.CategoryId).HasColumnName("categoryid");

            entity.HasOne(p => p.Category)
                  .WithMany(c => c.Products)
                  .HasForeignKey(p => p.CategoryId);
        });

        /* ------------------------- ORDER ------------------------- */
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("orders");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("orderid").ValueGeneratedOnAdd();
            entity.Property(e => e.Date).HasColumnName("orderdate");
            entity.Property(e => e.Required).HasColumnName("requireddate");
            entity.Property(e => e.Shipped).HasColumnName("shippeddate");
            entity.Property(e => e.Freight).HasColumnName("freight");
            entity.Property(e => e.ShipName).HasColumnName("shipname");
            entity.Property(e => e.ShipCity).HasColumnName("shipcity");
        });

        /* ------------------------- ORDER DETAILS ------------------------- */
        modelBuilder.Entity<OrderDetails>(entity =>
        {
            entity.ToTable("orderdetails");
            entity.HasKey(e => new { e.OrderId, e.ProductId });
            entity.Property(e => e.OrderId).HasColumnName("orderid");
            entity.Property(e => e.ProductId).HasColumnName("productid");
            entity.Property(e => e.UnitPrice).HasColumnName("unitprice");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Discount).HasColumnName("discount");

            entity.HasOne(e => e.Order)
                  .WithMany(o => o.OrderDetails)
                  .HasForeignKey(e => e.OrderId);

            entity.HasOne(e => e.Product)
                  .WithMany(p => p.OrderDetails)
                  .HasForeignKey(e => e.ProductId);
        });
    }
}
