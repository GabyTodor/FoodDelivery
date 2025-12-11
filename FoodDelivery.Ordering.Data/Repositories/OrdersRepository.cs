using FoodDelivery.Ordering.Data.Models;
using FoodDelivery.Ordering.Domain.Repositories;
using FoodDelivery.Ordering.Domain.ValueTypes;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using static FoodDelivery.Ordering.Domain.Models.FoodOrder;

namespace FoodDelivery.Ordering.Data.Repositories
{
    public class OrdersRepository : IOrdersRepository
    {
        private readonly OrderingContext _context;

        public OrdersRepository(OrderingContext context)
        {
            _context = context;
        }

        public async Task SavePlacedOrderAsync(PlacedOrder order)
        {
            // 1. găsim clientul după CustomerId.Value
            CustomerEntity customer = await _context.Customers
                .SingleAsync(c => c.Code == order.CustomerId.Value);

            // 2. găsim produsele după cod
            var productCodes = order.Lines
                .Select(l => l.ProductCode.Value)
                .ToList();

            var products = await _context.Products
                .Where(p => productCodes.Contains(p.Code))
                .ToListAsync();

            // map cod → ProductEntity
            var productsLookup = products.ToLookup(p => p.Code);

            // 3. creăm OrderEntity
            var orderEntity = new OrderEntity
            {
                Id = order.OrderId.Value,
                Date = order.PlacedDate,
                DeliveryAddress = order.DeliveryAddress.Value,
                CustomerId = customer.Id
            };

            // 4. creăm OrderItemEntity pentru fiecare linie
            foreach (var line in order.Lines)
            {
                ProductEntity product = productsLookup[line.ProductCode.Value].Single();

                var orderItem = new OrderItemEntity
                {
                    Order = orderEntity,
                    ProductId = product.Id,
                    Quantity = line.Quantity.Value
                };

                orderEntity.Items.Add(orderItem);
            }

            // 5. salvăm în DB
            _context.Orders.Add(orderEntity);
            await _context.SaveChangesAsync();
        }
    }
}
