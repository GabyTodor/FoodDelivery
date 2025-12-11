using FoodDelivery.Ordering.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Ordering.Data
{
    public class OrderingContext : DbContext
    {
        public OrderingContext(DbContextOptions<OrderingContext> options)
            : base(options)
        {
        }

        public DbSet<ProductEntity> Products { get; set; } = null!;
        public DbSet<CustomerEntity> Customers { get; set; } = null!;
        public DbSet<OrderEntity> Orders { get; set; } = null!;
        public DbSet<OrderItemEntity> OrderItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Products
            modelBuilder
                .Entity<ProductEntity>(entity =>
                {
                    entity.ToTable("Products");
                    entity.HasKey(p => p.Id);

                    entity.Property(p => p.Code)
                        .IsRequired()
                        .HasMaxLength(20);

                    entity.Property(p => p.Name)
                        .IsRequired()
                        .HasMaxLength(200);

                    entity.Property(p => p.Price)
                        .HasColumnType("decimal(18,2)");

                    entity.Property(p => p.QuantityType)
                        .IsRequired()
                        .HasMaxLength(20);
                });

            // Customers
            modelBuilder
                .Entity<CustomerEntity>(entity =>
                {
                    entity.ToTable("Customers");
                    entity.HasKey(c => c.Id);

                    entity.Property(c => c.Code)
                        .IsRequired()
                        .HasMaxLength(50);

                    entity.Property(c => c.Name)
                        .IsRequired()
                        .HasMaxLength(200);
                });

            // Orders
            modelBuilder
                .Entity<OrderEntity>(entity =>
                {
                    entity.ToTable("Orders");
                    entity.HasKey(o => o.Id);

                    entity.Property(o => o.Date)
                        .IsRequired();

                    entity.Property(o => o.DeliveryAddress)
                        .IsRequired()
                        .HasMaxLength(500);

                    entity
                        .HasOne(o => o.Customer)
                        .WithMany()
                        .HasForeignKey(o => o.CustomerId)
                        .OnDelete(DeleteBehavior.Restrict);
                });

            // OrderItems
            modelBuilder
                .Entity<OrderItemEntity>(entity =>
                {
                    entity.ToTable("OrderItems");
                    entity.HasKey(oi => oi.Id);

                    entity
                        .HasOne(oi => oi.Order)
                        .WithMany(o => o.Items)
                        .HasForeignKey(oi => oi.OrderId);

                    entity
                        .HasOne(oi => oi.Product)
                        .WithMany()
                        .HasForeignKey(oi => oi.ProductId);
                });
        }
    }
}
