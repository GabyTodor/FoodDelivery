using System;
using FoodDelivery.Billing.Domain.Models;
using FoodDelivery.Billing.Domain.ValueTypes;
using static FoodDelivery.Billing.Domain.Models.Invoice;

namespace FoodDelivery.Billing.Domain.Operations
{
    internal sealed class IssueInvoiceOperation : InvoiceOperation
    {
        private readonly Func<DateTime> _getCurrentTime;

        public IssueInvoiceOperation(Func<DateTime> getCurrentTime)
        {
            _getCurrentTime = getCurrentTime;
        }

        protected override IInvoice OnCalculated(CalculatedInvoice invoice)
        {
            DateTime now = _getCurrentTime();

            InvoiceId invoiceId = InvoiceId.New();

            string numberString = $"INV-{now.Year}-{now:MMddHHmmss}";
            InvoiceNumber number = new(numberString);

            return new IssuedInvoice(
                invoiceId,
                number,
                invoice.CustomerId,
                invoice.BillingAddress,
                invoice.VatPercentage,
                invoice.OrderId,
                invoice.Lines,
                invoice.Subtotal,
                invoice.VatAmount,
                invoice.Total,
                now);
        }
    }
}