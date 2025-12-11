using System.Collections.Generic;
using System.Linq;
using FoodDelivery.Billing.Domain.Models;
using FoodDelivery.Billing.Domain.ValueTypes;
using static FoodDelivery.Billing.Domain.Models.Invoice;

namespace FoodDelivery.Billing.Domain.Operations
{
    internal sealed class CalculateInvoiceTotalsOperation : InvoiceOperation
    {
        protected override IInvoice OnValidated(ValidatedInvoice invoice)
        {
            IEnumerable<CalculatedInvoiceLine> calculatedLines =
                invoice.Lines.Select(l =>
                {
                    Money linePrice = new(l.UnitPrice.Value * l.Quantity);
                    return new CalculatedInvoiceLine(
                        l.ProductCode,
                        l.ProductName,
                        l.Quantity,
                        l.UnitPrice,
                        linePrice);
                });

            var linesList = calculatedLines.ToList().AsReadOnly();

            Money subtotal = linesList
                .Select(l => l.LinePrice)
                .Aggregate(new Money(0m), (acc, m) => acc + m);

            Money vatAmount = new(subtotal.Value * invoice.VatPercentage / 100m);
            Money total = subtotal + vatAmount;

            return new CalculatedInvoice(
                invoice.CustomerId,
                invoice.BillingAddress,
                invoice.VatPercentage,
                invoice.OrderId,
                linesList,
                subtotal,
                vatAmount,
                total);
        }
    }
}