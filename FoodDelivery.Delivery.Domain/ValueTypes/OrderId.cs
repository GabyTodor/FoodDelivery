namespace FoodDelivery.Delivery.Domain.ValueTypes;

public record OrderId(Guid Value)
{
    public override string ToString() => Value.ToString();
}