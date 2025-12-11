using System.Collections.Generic;
using System.Linq;
using FoodDelivery.Ordering.Domain.Models;
using FoodDelivery.Ordering.Domain.ValueTypes;
using static FoodDelivery.Ordering.Domain.Models.FoodOrder;

namespace FoodDelivery.Ordering.Domain.Operations
{
    internal sealed class CalculateOrderOperation : OrderOperation
    {
        private readonly Func<FoodProductCode, Money> _getUnitPrice;

        internal CalculateOrderOperation(Func<FoodProductCode, Money> getUnitPrice)
        {
            _getUnitPrice = getUnitPrice;
        }

        protected override IOrder OnValidated(ValidatedOrder validOrder)
        {
            IEnumerable<CalculatedOrderLine> calculatedLines =
                validOrder.Lines.Select(line =>
                {
                    Money unitPrice = _getUnitPrice(line.ProductCode);
                    Money linePrice = new(unitPrice.Value * line.Quantity.Value);

                    return new CalculatedOrderLine(
                        line.ProductCode,
                        line.Quantity,
                        unitPrice,
                        linePrice);
                });

            var list = calculatedLines.ToList().AsReadOnly();

            Money total = list
                .Select(l => l.LinePrice)
                .Aggregate(new Money(0m), (acc, m) => acc + m);

            return new CalculatedOrder(
                validOrder.CustomerId,
                validOrder.DeliveryAddress,
                list,
                total);
        }
    }
}