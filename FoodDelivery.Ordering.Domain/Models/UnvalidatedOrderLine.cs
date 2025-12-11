namespace FoodDelivery.Ordering.Domain.Models
{
    public record UnvalidatedOrderLine(string ProductCode, int Quantity);
}