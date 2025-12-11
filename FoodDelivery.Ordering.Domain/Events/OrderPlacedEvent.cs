using System;
using System.Collections.Generic;
using System.Linq;
using static FoodDelivery.Ordering.Domain.Models.FoodOrder;

namespace FoodDelivery.Ordering.Domain.Models
{
    public static class OrderPlacedEvent
    {
        public interface IOrderPlacedEvent { }

        public record OrderPlacedSucceededEvent : IOrderPlacedEvent
        {
            public Guid OrderId { get; }
            public string CustomerId { get; }
            public string DeliveryAddress { get; }
            public IReadOnlyCollection<OrderLineDto> Lines { get; }
            public decimal TotalPrice { get; }
            public DateTime PlacedDate { get; }

            internal OrderPlacedSucceededEvent(
                Guid orderId,
                string customerId,
                string deliveryAddress,
                IReadOnlyCollection<OrderLineDto> lines,
                decimal totalPrice,
                DateTime placedDate)
            {
                OrderId = orderId;
                CustomerId = customerId;
                DeliveryAddress = deliveryAddress;
                Lines = lines;
                TotalPrice = totalPrice;
                PlacedDate = placedDate;
            }
        }

        public record OrderPlacedFailedEvent : IOrderPlacedEvent
        {
            public IEnumerable<string> Reasons { get; }

            internal OrderPlacedFailedEvent(string reason)
            {
                Reasons = new[] { reason };
            }

            internal OrderPlacedFailedEvent(IEnumerable<string> reasons)
            {
                Reasons = reasons;
            }
        }

        public record OrderLineDto(
            string ProductCode,
            int Quantity,
            decimal UnitPrice,
            decimal LinePrice);

        public static IOrderPlacedEvent ToEvent(this IOrder order) =>
            order switch
            {
                UnvalidatedOrder _ => new OrderPlacedFailedEvent("Unexpected unvalidated state"),
                ValidatedOrder _   => new OrderPlacedFailedEvent("Unexpected validated state"),
                CalculatedOrder _  => new OrderPlacedFailedEvent("Unexpected calculated state"),

                InvalidOrder invalid => new OrderPlacedFailedEvent(invalid.Reasons),

                PlacedOrder placed => new OrderPlacedSucceededEvent(
                    placed.OrderId.Value,
                    placed.CustomerId.Value,
                    placed.DeliveryAddress.Value,
                    placed.Lines.Select(l => new OrderLineDto(
                        l.ProductCode.Value,
                        l.Quantity.Value,
                        l.UnitPrice.Value,
                        l.LinePrice.Value)).ToList(),
                    placed.TotalPrice.Value,
                    placed.PlacedDate),

                _ => throw new NotImplementedException()
            };
    }
}
