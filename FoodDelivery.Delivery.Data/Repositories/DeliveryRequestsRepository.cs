using FoodDelivery.Delivery.Data.Entities;
using FoodDelivery.Delivery.Domain.Models;
using FoodDelivery.Delivery.Domain.Repositories;
using FoodDelivery.Delivery.Domain.ValueTypes;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Delivery.Data.Repositories
{
    public class DeliveryRequestsRepository : IDeliveryRequestsRepository
    {
        private readonly DeliveryDbContext _context;

        public DeliveryRequestsRepository(DeliveryDbContext context)
        {
            _context = context;
        }

        public async Task<PendingDeliveryRequest?> LoadPendingByIdAsync(DeliveryRequestId id)
        {
            // citim doar dacă statusul este Pending
            var entity = await _context.DeliveryRequests
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id.Value && x.Status == "Pending");

            if (entity is null)
            {
                return null;
            }

            return new PendingDeliveryRequest(
                new DeliveryRequestId(entity.Id),
                new InvoiceId(entity.InvoiceId),
                new OrderId(entity.OrderId),
                new CustomerId(entity.CustomerId),
                new DeliveryAddress(entity.DeliveryAddress),
                entity.CreatedAt
            );
        }

        public async Task SaveCompletedAsync(CompletedDeliveryRequest delivery)
        {
            var entity = await _context.DeliveryRequests
                .FirstOrDefaultAsync(x => x.Id == delivery.Id.Value);

            if (entity is null)
            {
                throw new InvalidOperationException(
                    $"DeliveryRequest {delivery.Id.Value} not found in database.");
            }

            entity.Status = "Completed";
            //entity.CompletedAt = delivery.CompletedAt;

            await _context.SaveChangesAsync();
        }
    }
}