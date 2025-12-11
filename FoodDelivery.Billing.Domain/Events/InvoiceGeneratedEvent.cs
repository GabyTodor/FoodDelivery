using System;
using System.Collections.Generic;
using System.Linq;
using FoodDelivery.Billing.Domain.ValueTypes;
using static FoodDelivery.Billing.Domain.Models.Invoice;

namespace FoodDelivery.Billing.Domain.Events
{
    public static class InvoiceGeneratedEvent
    {
        public interface IInvoiceGeneratedEvent { }

        public record InvoiceGeneratedSucceededEvent : IInvoiceGeneratedEvent
        {
            public Guid InvoiceId { get; }
            public string InvoiceNumber { get; }
            public Guid OrderId { get; }
            public string CustomerId { get; }
            public decimal Total { get; }
            public DateTime IssuedDate { get; }

            internal InvoiceGeneratedSucceededEvent(
                Guid invoiceId,
                string invoiceNumber,
                Guid orderId,
                string customerId,
                decimal total,
                DateTime issuedDate)
            {
                InvoiceId = invoiceId;
                InvoiceNumber = invoiceNumber;
                OrderId = orderId;
                CustomerId = customerId;
                Total = total;
                IssuedDate = issuedDate;
            }
        }

        public record InvoiceGeneratedFailedEvent : IInvoiceGeneratedEvent
        {
            public IEnumerable<string> Reasons { get; }

            internal InvoiceGeneratedFailedEvent(IEnumerable<string> reasons)
            {
                Reasons = reasons;
            }

            internal InvoiceGeneratedFailedEvent(string reason)
            {
                Reasons = new[] { reason };
            }
        }

        public static IInvoiceGeneratedEvent ToEvent(this IInvoice invoice) =>
            invoice switch
            {
                UnvalidatedInvoice _ => new InvoiceGeneratedFailedEvent("Unexpected unvalidated state."),
                ValidatedInvoice _   => new InvoiceGeneratedFailedEvent("Unexpected validated state."),
                CalculatedInvoice _  => new InvoiceGeneratedFailedEvent("Unexpected calculated state."),
                InvalidInvoice invalid =>
                    new InvoiceGeneratedFailedEvent(invalid.Reasons),
                IssuedInvoice issued =>
                    new InvoiceGeneratedSucceededEvent(
                        issued.InvoiceId.Value,
                        issued.InvoiceNumber.Value,
                        issued.OrderId,
                        issued.CustomerId.Value,
                        issued.Total.Value,
                        issued.IssuedDate),
                _ => throw new NotImplementedException()
            };
    }
}
