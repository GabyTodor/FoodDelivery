using FoodDelivery.Delivery.Domain.Models;
using FoodDelivery.Delivery.Domain.ValueTypes;

namespace FoodDelivery.Delivery.Domain.Events
{
    public interface IDeliveryCompletedEvent { }

    public record DeliveryCompletedSucceededEvent(
        Guid DeliveryRequestId,
        Guid OrderId,
        string CustomerId,
        string DeliveryAddress,
        DateTime CompletedAt
    ) : IDeliveryCompletedEvent;

    public record DeliveryCompletedFailedEvent(
        Guid DeliveryRequestId,
        IEnumerable<string> Reasons
    ) : IDeliveryCompletedEvent;

    public static class DeliveryCompletedEventConversions
    {
        public static IDeliveryCompletedEvent ToEvent(this IDeliveryRequest deliveryRequest) =>
            deliveryRequest switch
            {
                CompletedDeliveryRequest completed => new DeliveryCompletedSucceededEvent(
                    completed.Id.Value,
                    completed.OrderId.Value,
                    completed.CustomerId.Value,
                    completed.DeliveryAddress.Value,
                    completed.CompletedAt
                ),
                FailedDeliveryRequest failed => new DeliveryCompletedFailedEvent(
                    failed.Id.Value,
                    failed.Reasons
                ),
                PendingDeliveryRequest pending => new DeliveryCompletedFailedEvent(
                    pending.Id.Value,
                    new[] { "Delivery has not been completed yet." }
                ),
                _ => new DeliveryCompletedFailedEvent(
                    Guid.Empty,
                    new[] { "Unknown delivery state." }
                )
            };
    }
}