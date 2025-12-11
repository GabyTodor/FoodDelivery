namespace FoodDelivery.Delivery.Domain.Workflows
{
    public record CompleteDeliveryCommand(Guid DeliveryRequestId);
}