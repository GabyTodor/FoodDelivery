using FoodDelivery.Ordering.Domain.ValueTypes;

namespace FoodDelivery.Ordering.Domain.Models
{
    public record CalculatedOrderLine(
        FoodProductCode ProductCode,
        OrderQuantity Quantity,
        Money UnitPrice,
        Money LinePrice);
}