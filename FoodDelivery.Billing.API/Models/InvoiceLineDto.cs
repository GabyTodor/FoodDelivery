namespace FoodDelivery.Billing.API.Models
{
    // O linie de factură primită de la Ordering.API
    public class InvoiceLineDto
    {
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}