using System.Collections.Generic;
using FoodDelivery.Billing.Domain.Models;

namespace FoodDelivery.Billing.Domain.Workflows
{
    // Comanda primită din Billing.API (care la rândul ei e apelată de Ordering.API)
    public record GenerateInvoiceCommand(
        Guid OrderId,
        string CustomerId,
        string BillingAddress,
        decimal VatPercentage,
        IReadOnlyCollection<UnvalidatedInvoiceLine> Lines);
}