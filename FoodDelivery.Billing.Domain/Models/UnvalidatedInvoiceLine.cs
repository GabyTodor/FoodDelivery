namespace FoodDelivery.Billing.Domain.Models
{
    // Date brute primite de la Ordering.API pentru o linie de factură
    public record UnvalidatedInvoiceLine(
        string ProductCode,
        string ProductName,
        int Quantity,
        decimal UnitPrice);
}