using FoodDelivery.Delivery.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Delivery.Data
{
    public class DeliveryDbContext : DbContext
    {
        public DeliveryDbContext(DbContextOptions<DeliveryDbContext> options)
            : base(options)
        {
        }

        public DbSet<DeliveryRequestEntity> DeliveryRequests => Set<DeliveryRequestEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DeliveryRequestEntity>(builder =>
            {
                builder.ToTable("DeliveryRequests");

                builder.HasKey(x => x.Id);

                builder.Property(x => x.CustomerId)
                    .IsRequired()
                    .HasMaxLength(50);

                builder.Property(x => x.DeliveryAddress)
                    .IsRequired()
                    .HasMaxLength(500);

                builder.Property(x => x.Status)
                    .IsRequired()
                    .HasMaxLength(50);

                builder.Property(x => x.CreatedAt)
                    .IsRequired();

                // builder.Property(x => x.CompletedAt)
                //     .IsRequired(false);
            });
        }
    }
}