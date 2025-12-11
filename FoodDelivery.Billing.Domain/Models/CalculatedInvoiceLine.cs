using FoodDelivery.Billing.Domain.ValueTypes;

namespace FoodDelivery.Billing.Domain.Models
{
    public record CalculatedInvoiceLine(
        string ProductCode,
        string ProductName,
        int Quantity,
        Money UnitPrice,
        Money LinePrice);
}