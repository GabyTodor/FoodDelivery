using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using FoodDelivery.Ordering.API.Models;
using FoodDelivery.Ordering.Domain.Models;
using FoodDelivery.Ordering.Domain.Workflows;

namespace FoodDelivery.Ordering.API
{
    public static class OrderMappings
    {
        public static PlaceOrderCommand ToCommand(this InputOrder input)
        {
            ReadOnlyCollection<UnvalidatedOrderLine> lines = input.Lines
                .Select(l => new UnvalidatedOrderLine(l.ProductCode, l.Quantity))
                .ToList()
                .AsReadOnly();

            return new PlaceOrderCommand(
                input.CustomerCode,
                input.DeliveryAddress,
                lines);
        }
    }
}