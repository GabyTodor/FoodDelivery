using System;
using FoodDelivery.Ordering.Domain.Models;
using FoodDelivery.Ordering.Domain.ValueTypes;
using static FoodDelivery.Ordering.Domain.Models.FoodOrder;

namespace FoodDelivery.Ordering.Domain.Operations
{
    internal sealed class PlaceOrderOperation : OrderOperation
    {
        protected override IOrder OnCalculated(CalculatedOrder calculatedOrder)
        {
            var placed = new PlacedOrder(
                OrderId.New(),
                calculatedOrder.CustomerId,
                calculatedOrder.DeliveryAddress,
                calculatedOrder.Lines,
                calculatedOrder.TotalPrice,
                DateTime.Now);

            return placed;
        }
    }
}