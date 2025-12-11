using System.Collections.Generic;
using FoodDelivery.Billing.Domain.ValueTypes;

namespace FoodDelivery.Billing.Domain.Models
{
    public static class Invoice
    {
        public interface IInvoice { }

        // Stare inițială – date brute venite din API
        public record UnvalidatedInvoice : IInvoice
        {
            public UnvalidatedInvoice(
                IReadOnlyCollection<UnvalidatedInvoiceLine> lines,
                string customerId,
                string billingAddress,
                decimal vatPercentage,
                Guid orderId)
            {
                Lines = lines;
                CustomerId = customerId;
                BillingAddress = billingAddress;
                VatPercentage = vatPercentage;
                OrderId = orderId;
            }

            public IReadOnlyCollection<UnvalidatedInvoiceLine> Lines { get; }
            public string CustomerId { get; }
            public string BillingAddress { get; }
            public decimal VatPercentage { get; }
            public Guid OrderId { get; }
        }

        public record InvalidInvoice : IInvoice
        {
            internal InvalidInvoice(UnvalidatedInvoice original, IEnumerable<string> reasons)
            {
                Original = original;
                Reasons = reasons;
            }

            public UnvalidatedInvoice Original { get; }
            public IEnumerable<string> Reasons { get; }
        }

        public record ValidatedInvoice : IInvoice
        {
            internal ValidatedInvoice(
                CustomerId customerId,
                string billingAddress,
                decimal vatPercentage,
                Guid orderId,
                IReadOnlyCollection<ValidatedInvoiceLine> lines)
            {
                CustomerId = customerId;
                BillingAddress = billingAddress;
                VatPercentage = vatPercentage;
                OrderId = orderId;
                Lines = lines;
            }

            public CustomerId CustomerId { get; }
            public string BillingAddress { get; }
            public decimal VatPercentage { get; }
            public Guid OrderId { get; }
            public IReadOnlyCollection<ValidatedInvoiceLine> Lines { get; }
        }

        public record CalculatedInvoice : IInvoice
        {
            internal CalculatedInvoice(
                CustomerId customerId,
                string billingAddress,
                decimal vatPercentage,
                Guid orderId,
                IReadOnlyCollection<CalculatedInvoiceLine> lines,
                Money subtotal,
                Money vatAmount,
                Money total)
            {
                CustomerId = customerId;
                BillingAddress = billingAddress;
                VatPercentage = vatPercentage;
                OrderId = orderId;
                Lines = lines;
                Subtotal = subtotal;
                VatAmount = vatAmount;
                Total = total;
            }

            public CustomerId CustomerId { get; }
            public string BillingAddress { get; }
            public decimal VatPercentage { get; }
            public Guid OrderId { get; }
            public IReadOnlyCollection<CalculatedInvoiceLine> Lines { get; }
            public Money Subtotal { get; }
            public Money VatAmount { get; }
            public Money Total { get; }
        }

        public record IssuedInvoice : IInvoice
        {
            internal IssuedInvoice(
                InvoiceId invoiceId,
                InvoiceNumber invoiceNumber,
                CustomerId customerId,
                string billingAddress,
                decimal vatPercentage,
                Guid orderId,
                IReadOnlyCollection<CalculatedInvoiceLine> lines,
                Money subtotal,
                Money vatAmount,
                Money total,
                DateTime issuedDate)
            {
                InvoiceId = invoiceId;
                InvoiceNumber = invoiceNumber;
                CustomerId = customerId;
                BillingAddress = billingAddress;
                VatPercentage = vatPercentage;
                OrderId = orderId;
                Lines = lines;
                Subtotal = subtotal;
                VatAmount = vatAmount;
                Total = total;
                IssuedDate = issuedDate;
            }

            public InvoiceId InvoiceId { get; }
            public InvoiceNumber InvoiceNumber { get; }
            public CustomerId CustomerId { get; }
            public string BillingAddress { get; }
            public decimal VatPercentage { get; }
            public Guid OrderId { get; }
            public IReadOnlyCollection<CalculatedInvoiceLine> Lines { get; }
            public Money Subtotal { get; }
            public Money VatAmount { get; }
            public Money Total { get; }
            public DateTime IssuedDate { get; }
        }
    }
}
