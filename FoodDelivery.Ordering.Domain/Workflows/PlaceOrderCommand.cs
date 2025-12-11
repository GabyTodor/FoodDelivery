using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FoodDelivery.Ordering.Domain.Models;
using FoodDelivery.Ordering.Domain.Operations;
using FoodDelivery.Ordering.Domain.Repositories;
using FoodDelivery.Ordering.Domain.ValueTypes;
using Microsoft.Extensions.Logging;
using static FoodDelivery.Ordering.Domain.Models.FoodOrder;
using static FoodDelivery.Ordering.Domain.Models.OrderPlacedEvent;

namespace FoodDelivery.Ordering.Domain.Workflows
{
    public record PlaceOrderCommand(
        string CustomerCode,
        string DeliveryAddress,
        IReadOnlyCollection<UnvalidatedOrderLine> InputOrderLines);

    public class PlaceOrderWorkflow
    {
        private readonly ICustomersRepository _customersRepository;
        private readonly IProductsRepository _productsRepository;
        private readonly IOrdersRepository _ordersRepository;
        private readonly ILogger<PlaceOrderWorkflow> _logger;

        public PlaceOrderWorkflow(
            ICustomersRepository customersRepository,
            IProductsRepository productsRepository,
            IOrdersRepository ordersRepository,
            ILogger<PlaceOrderWorkflow> logger)
        {
            _customersRepository = customersRepository;
            _productsRepository = productsRepository;
            _ordersRepository = ordersRepository;
            _logger = logger;
        }

        public async Task<IOrderPlacedEvent> ExecuteAsync(PlaceOrderCommand command)
        {
            try
            {
                // 1. Load state from DB
                List<CustomerId> existingCustomers =
                    await _customersRepository.GetExistingCustomersAsync(new[] { command.CustomerCode });

                IEnumerable<string> productCodes =
                    command.InputOrderLines.Select(l => l.ProductCode);

                List<(FoodProductCode Code, Money UnitPrice)> existingProducts =
                    await _productsRepository.GetExistingProductsAsync(productCodes);

                // 2. Business logic pur
                IOrder order = ExecuteBusinessLogic(command, existingCustomers, existingProducts);

                // 3. Save if placed
                if (order is PlacedOrder placedOrder)
                {
                    await _ordersRepository.SavePlacedOrderAsync(placedOrder);
                }

                // 4. Event
                return order.ToEvent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while placing order");
                return new OrderPlacedFailedEvent("Unexpected error while placing order");
            }
        }

        private static IOrder ExecuteBusinessLogic(
            PlaceOrderCommand command,
            List<CustomerId> existingCustomers,
            List<(FoodProductCode Code, Money UnitPrice)> existingProducts)
        {
            Func<CustomerId, bool> checkCustomerExists =
                c => existingCustomers.Any(ec => ec.Value == c.Value);

            Func<FoodProductCode, bool> checkProductExists =
                code => existingProducts.Any(p => p.Code.Value == code.Value);

            Func<FoodProductCode, Money> getUnitPrice =
                code => existingProducts.First(p => p.Code.Value == code.Value).UnitPrice;

            UnvalidatedOrder unvalidatedOrder = new(
                command.InputOrderLines,
                command.CustomerCode,
                command.DeliveryAddress);

            IOrder order = new ValidateOrderOperation(checkCustomerExists, checkProductExists)
                .Transform(unvalidatedOrder);

            order = new CalculateOrderOperation(getUnitPrice).Transform(order);

            order = new PlaceOrderOperation().Transform(order);

            return order;
        }
    }
}
