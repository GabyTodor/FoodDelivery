using System.Collections.ObjectModel;
using System.Linq;
using FoodDelivery.Billing.API.Models;
using FoodDelivery.Billing.Domain.Models;
using FoodDelivery.Billing.Domain.Workflows;

namespace FoodDelivery.Billing.API
{
    public static class InvoiceMappings
    {
        public static GenerateInvoiceCommand ToCommand(this GenerateInvoiceRequest request)
        {
            ReadOnlyCollection<UnvalidatedInvoiceLine> lines = request.Lines
                .Select(l => new UnvalidatedInvoiceLine(
                    l.ProductCode,
                    l.ProductName,
                    l.Quantity,
                    l.UnitPrice))
                .ToList()
                .AsReadOnly();

            return new GenerateInvoiceCommand(
                request.OrderId,
                request.CustomerId,
                request.BillingAddress,
                request.VatPercentage,
                lines);
        }
    }
}