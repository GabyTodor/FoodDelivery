using System.Collections.Generic;
using FoodDelivery.Ordering.Domain.ValueTypes;

namespace FoodDelivery.Ordering.Domain.Models
{
    public static class FoodOrder
    {
        public interface IOrder { }

        public record UnvalidatedOrder : IOrder
        {
            public UnvalidatedOrder(
                IReadOnlyCollection<UnvalidatedOrderLine> lines,
                string customerId,
                string deliveryAddress)
            {
                Lines = lines;
                CustomerId = customerId;
                DeliveryAddress = deliveryAddress;
            }

            public IReadOnlyCollection<UnvalidatedOrderLine> Lines { get; }
            public string CustomerId { get; }
            public string DeliveryAddress { get; }
        }

        public record InvalidOrder : IOrder
        {
            internal InvalidOrder(UnvalidatedOrder originalOrder, IEnumerable<string> reasons)
            {
                OriginalOrder = originalOrder;
                Reasons = reasons;
            }

            public UnvalidatedOrder OriginalOrder { get; }
            public IEnumerable<string> Reasons { get; }
        }

        public record ValidatedOrder : IOrder
        {
            internal ValidatedOrder(
                CustomerId customerId,
                DeliveryAddress deliveryAddress,
                IReadOnlyCollection<ValidatedOrderLine> lines)
            {
                CustomerId = customerId;
                DeliveryAddress = deliveryAddress;
                Lines = lines;
            }

            public CustomerId CustomerId { get; }
            public DeliveryAddress DeliveryAddress { get; }
            public IReadOnlyCollection<ValidatedOrderLine> Lines { get; }
        }

        public record CalculatedOrder : IOrder
        {
            internal CalculatedOrder(
                CustomerId customerId,
                DeliveryAddress deliveryAddress,
                IReadOnlyCollection<CalculatedOrderLine> lines,
                Money totalPrice)
            {
                CustomerId = customerId;
                DeliveryAddress = deliveryAddress;
                Lines = lines;
                TotalPrice = totalPrice;
            }

            public CustomerId CustomerId { get; }
            public DeliveryAddress DeliveryAddress { get; }
            public IReadOnlyCollection<CalculatedOrderLine> Lines { get; }
            public Money TotalPrice { get; }
        }

        public record PlacedOrder : IOrder
        {
            internal PlacedOrder(
                OrderId orderId,
                CustomerId customerId,
                DeliveryAddress deliveryAddress,
                IReadOnlyCollection<CalculatedOrderLine> lines,
                Money totalPrice,
                DateTime placedDate)
            {
                OrderId = orderId;
                CustomerId = customerId;
                DeliveryAddress = deliveryAddress;
                Lines = lines;
                TotalPrice = totalPrice;
                PlacedDate = placedDate;
            }

            public OrderId OrderId { get; }
            public CustomerId CustomerId { get; }
            public DeliveryAddress DeliveryAddress { get; }
            public IReadOnlyCollection<CalculatedOrderLine> Lines { get; }
            public Money TotalPrice { get; }
            public DateTime PlacedDate { get; }
        }
    }
}
