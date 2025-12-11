using FoodDelivery.Billing.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Billing.Data
{
    public class BillingContext : DbContext
    {
        public BillingContext(DbContextOptions<BillingContext> options)
            : base(options)
        {
        }

        public DbSet<InvoiceEntity> Invoices { get; set; } = null!;
        public DbSet<InvoiceLineEntity> InvoiceLines { get; set; } = null!;
        public DbSet<DeliveryRequestEntity> DeliveryRequests { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Invoices
            modelBuilder.Entity<InvoiceEntity>(entity =>
            {
                entity.ToTable("Invoices");
                entity.HasKey(i => i.Id);

                entity.Property(i => i.InvoiceNumber)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(i => i.OrderId)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(i => i.CustomerId)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(i => i.BillingAddress)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(i => i.VatPercentage)
                    .HasColumnType("decimal(5,2)");

                entity.Property(i => i.Subtotal)
                    .HasColumnType("decimal(18,2)");

                entity.Property(i => i.VatAmount)
                    .HasColumnType("decimal(18,2)");

                entity.Property(i => i.Total)
                    .HasColumnType("decimal(18,2)");

                entity.Property(i => i.IssuedDate)
                    .IsRequired();
            });

            // InvoiceLines
            modelBuilder.Entity<InvoiceLineEntity>(entity =>
            {
                entity.ToTable("InvoiceLines");
                entity.HasKey(l => l.Id);

                entity.Property(l => l.ProductCode)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(l => l.ProductName)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(l => l.UnitPrice)
                    .HasColumnType("decimal(18,2)");

                entity.Property(l => l.LinePrice)
                    .HasColumnType("decimal(18,2)");

                entity.HasOne(l => l.Invoice)
                    .WithMany(i => i.Lines)
                    .HasForeignKey(l => l.InvoiceId);
            });

            // DeliveryRequests
            modelBuilder.Entity<DeliveryRequestEntity>(entity =>
            {
                entity.ToTable("DeliveryRequests");
                entity.HasKey(d => d.Id);

                entity.Property(d => d.OrderId)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(d => d.CustomerId)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(d => d.DeliveryAddress)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(d => d.Status)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(d => d.CreatedAt)
                    .IsRequired();
            });
        }
    }
}
