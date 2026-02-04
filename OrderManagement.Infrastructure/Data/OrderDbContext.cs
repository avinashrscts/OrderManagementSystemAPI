using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;


namespace OrderManagement.Infrastructure.Data
{
        public class OrderDbContext : DbContext
        {
            public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

            // DbSets
            public DbSet<Customer> Customers { get; set; }
            public DbSet<Product> Products { get; set; }
            public DbSet<Order> Orders { get; set; }
            public DbSet<OrderItem> OrderItems { get; set; }
            public DbSet<ReturnRequest> ReturnRequests { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // Customer: unique Email & Phone
                modelBuilder.Entity<Customer>()
                    .HasIndex(c => c.Email)
                    .IsUnique();

                modelBuilder.Entity<Customer>()
                    .HasIndex(c => c.Phone)
                    .IsUnique();

                // Product: unique SKU
                modelBuilder.Entity<Product>()
                    .HasIndex(p => p.SKU)
                    .IsUnique();

                // Order → OrderItems (1-to-many)
                modelBuilder.Entity<Order>()
                    .HasMany(o => o.Items)
                    .WithOne()
                    .HasForeignKey(i => i.Id);

                // Decimal precision for money fields
                modelBuilder.Entity<Product>()
                    .Property(p => p.Price)
                    .HasColumnType("decimal(18,2)");

                modelBuilder.Entity<OrderItem>()
                    .Property(i => i.UnitPrice)
                    .HasColumnType("decimal(18,2)");

                modelBuilder.Entity<Order>()
                    .Property(o => o.TotalAmount)
                    .HasColumnType("decimal(18,2)");

                // ReturnRequest → Order (many-to-one)
                modelBuilder.Entity<ReturnRequest>()
                    .HasOne<Order>()
                    .WithMany()
                    .HasForeignKey(r => r.OrderId);
            }
        }
    
}
