using System.Collections.Generic;
using System.Linq;
using FoodDelivery.Billing.Domain.Models;
using FoodDelivery.Billing.Domain.ValueTypes;
using static FoodDelivery.Billing.Domain.Models.Invoice;

namespace FoodDelivery.Billing.Domain.Operations
{
    internal sealed class ValidateInvoiceOperation : InvoiceOperation
    {
        protected override IInvoice OnUnvalidated(UnvalidatedInvoice unvalidated)
        {
            var errors = new List<string>();

            // Customer
            CustomerId? customerId = null;
            if (string.IsNullOrWhiteSpace(unvalidated.CustomerId))
            {
                errors.Add("CustomerId is required.");
            }
            else
            {
                customerId = new CustomerId(unvalidated.CustomerId);
            }

            // Address
            if (string.IsNullOrWhiteSpace(unvalidated.BillingAddress))
            {
                errors.Add("Billing address is required.");
            }

            // VAT
            if (unvalidated.VatPercentage < 0 || unvalidated.VatPercentage > 100)
            {
                errors.Add($"Invalid VAT percentage ({unvalidated.VatPercentage}).");
            }

            // Lines
            var validatedLines = new List<ValidatedInvoiceLine>();
            if (!unvalidated.Lines.Any())
            {
                errors.Add("Invoice must contain at least one line.");
            }
            else
            {
                foreach (var line in unvalidated.Lines)
                {
                    var lineErrors = new List<string>();

                    if (string.IsNullOrWhiteSpace(line.ProductCode))
                        lineErrors.Add("Product code is required.");

                    if (string.IsNullOrWhiteSpace(line.ProductName))
                        lineErrors.Add($"Product name is required for {line.ProductCode}.");

                    if (line.Quantity <= 0)
                        lineErrors.Add($"Quantity must be positive for {line.ProductCode}.");

                    if (line.UnitPrice < 0)
                        lineErrors.Add($"Unit price must be non negative for {line.ProductCode}.");

                    if (!lineErrors.Any())
                    {
                        validatedLines.Add(new ValidatedInvoiceLine(
                            line.ProductCode,
                            line.ProductName,
                            line.Quantity,
                            new Money(line.UnitPrice)));
                    }
                    else
                    {
                        errors.AddRange(lineErrors);
                    }
                }
            }

            if (errors.Any() || customerId is null)
            {
                return new InvalidInvoice(unvalidated, errors);
            }

            return new ValidatedInvoice(
                customerId!,
                unvalidated.BillingAddress,
                unvalidated.VatPercentage,
                unvalidated.OrderId,
                validatedLines.AsReadOnly());
        }
    }
}
