using FoodDelivery.Billing.Data.Models;
using FoodDelivery.Billing.Domain.Repositories;
using System;
using System.Threading.Tasks;
using static FoodDelivery.Billing.Domain.Models.Invoice;

namespace FoodDelivery.Billing.Data.Repositories
{
    public class DeliveryRequestsRepository : IDeliveryRequestsRepository
    {
        private readonly BillingContext _context;

        public DeliveryRequestsRepository(BillingContext context)
        {
            _context = context;
        }

        public async Task CreateDeliveryRequestAsync(IssuedInvoice invoice)
        {
            var delivery = new DeliveryRequestEntity
            {
                Id = Guid.NewGuid(),
                InvoiceId = invoice.InvoiceId.Value,
                OrderId = invoice.OrderId,
                CustomerId = invoice.CustomerId.Value,
                DeliveryAddress = invoice.BillingAddress,
                Status = "Pending",
                CreatedAt = invoice.IssuedDate
            };

            _context.DeliveryRequests.Add(delivery);
            await _context.SaveChangesAsync();
        }
    }
}