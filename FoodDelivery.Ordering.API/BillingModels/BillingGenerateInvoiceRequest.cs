using System.Collections.Generic;

namespace FoodDelivery.Ordering.API.BillingModels
{
    public class BillingGenerateInvoiceRequest
    {
        public string OrderId { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public string BillingAddress { get; set; } = string.Empty;
        public decimal VatPercentage { get; set; } = 19m;

        public List<BillingInvoiceLineDto> Lines { get; set; } = new();
    }
}