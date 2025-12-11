using FoodDelivery.Billing.Data.Models;
using FoodDelivery.Billing.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using static FoodDelivery.Billing.Domain.Models.Invoice;

namespace FoodDelivery.Billing.Data.Repositories
{
    public class InvoicesRepository : IInvoicesRepository
    {
        private readonly BillingContext _context;

        public InvoicesRepository(BillingContext context)
        {
            _context = context;
        }

        public async Task SaveIssuedInvoiceAsync(IssuedInvoice invoice)
        {
            var invoiceEntity = new InvoiceEntity
            {
                Id = invoice.InvoiceId.Value,
                InvoiceNumber = invoice.InvoiceNumber.Value,
                OrderId = invoice.OrderId,
                CustomerId = invoice.CustomerId.Value,
                BillingAddress = invoice.BillingAddress,
                VatPercentage = invoice.VatPercentage,
                Subtotal = invoice.Subtotal.Value,
                VatAmount = invoice.VatAmount.Value,
                Total = invoice.Total.Value,
                IssuedDate = invoice.IssuedDate
            };

            foreach (var line in invoice.Lines)
            {
                var lineEntity = new InvoiceLineEntity
                {
                    Invoice = invoiceEntity,
                    ProductCode = line.ProductCode,
                    ProductName = line.ProductName,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice.Value,
                    LinePrice = line.LinePrice.Value
                };

                invoiceEntity.Lines.Add(lineEntity);
            }

            _context.Invoices.Add(invoiceEntity);
            await _context.SaveChangesAsync();
        }
    }
}