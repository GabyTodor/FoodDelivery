namespace FoodDelivery.Billing.Data.Models
{
    public class InvoiceLineEntity
    {
        public int Id { get; set; }                 // PK

        public Guid InvoiceId { get; set; }         // FK spre InvoiceEntity
        public InvoiceEntity? Invoice { get; set; }

        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }
        public decimal LinePrice { get; set; }
    }
}