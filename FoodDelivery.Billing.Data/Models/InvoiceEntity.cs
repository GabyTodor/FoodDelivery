namespace FoodDelivery.Billing.Data.Models
{
    public class InvoiceEntity
    {
        public Guid Id { get; set; }                // InvoiceId.Value
        public string InvoiceNumber { get; set; } = string.Empty;

        public Guid OrderId { get; set; }     // legătură logică cu comanda
        public string CustomerId { get; set; } = string.Empty;  // CustomerId.Value

        public string BillingAddress { get; set; } = string.Empty;
        public decimal VatPercentage { get; set; }

        public decimal Subtotal { get; set; }
        public decimal VatAmount { get; set; }
        public decimal Total { get; set; }

        public DateTime IssuedDate { get; set; }

        public ICollection<InvoiceLineEntity> Lines { get; set; } = new List<InvoiceLineEntity>();
    }
}