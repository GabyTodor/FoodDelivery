using FoodDelivery.Ordering.Domain.ValueTypes;

namespace FoodDelivery.Ordering.Domain.Models
{
    public record ValidatedOrderLine(
        FoodProductCode ProductCode,
        OrderQuantity Quantity);
}