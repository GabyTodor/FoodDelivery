using FoodDelivery.Billing.Domain.ValueTypes;

namespace FoodDelivery.Billing.Domain.Models
{
    public record ValidatedInvoiceLine(
        string ProductCode,
        string ProductName,
        int Quantity,
        Money UnitPrice);
}