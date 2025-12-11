namespace FoodDelivery.Delivery.Domain.ValueTypes;

public record InvoiceId(Guid Value)
{
    public override string ToString() => Value.ToString();
}