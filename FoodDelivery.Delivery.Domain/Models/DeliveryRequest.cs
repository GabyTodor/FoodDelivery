using FoodDelivery.Delivery.Domain.ValueTypes;

namespace FoodDelivery.Delivery.Domain.Models
{
    public interface IDeliveryRequest { }

    // corespunde unei înregistrări din DeliveryRequests cu Status = 'Pending'
    public record PendingDeliveryRequest(
        DeliveryRequestId Id,
        InvoiceId InvoiceId,
        OrderId OrderId,
        CustomerId CustomerId,
        DeliveryAddress DeliveryAddress,
        DateTime CreatedAt
    ) : IDeliveryRequest;

    // stare după ce livrarea este completată
    public record CompletedDeliveryRequest(
        DeliveryRequestId Id,
        InvoiceId InvoiceId,
        OrderId OrderId,
        CustomerId CustomerId,
        DeliveryAddress DeliveryAddress,
        DateTime CreatedAt,
        DateTime CompletedAt
    ) : IDeliveryRequest;

    // stare pentru erori în workflow
    public record FailedDeliveryRequest(
        DeliveryRequestId Id,
        IEnumerable<string> Reasons
    ) : IDeliveryRequest;
}