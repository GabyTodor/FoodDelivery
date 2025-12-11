using System.Collections.Generic;

namespace FoodDelivery.Billing.API.Models
{
    // Request-ul primit la POST /invoices
    public class GenerateInvoiceRequest
    {
        public Guid OrderId { get; set; } 
        public string CustomerId { get; set; } = string.Empty;
        public string BillingAddress { get; set; } = string.Empty;

        // de ex. 19 pentru 19%
        public decimal VatPercentage { get; set; } = 19m;

        public List<InvoiceLineDto> Lines { get; set; } = new();
    }
}