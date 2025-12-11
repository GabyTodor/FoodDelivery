namespace FoodDelivery.Billing.Data.Models
{
    public class DeliveryRequestEntity
    {
        public Guid Id { get; set; }                // PK separat pentru request

        public Guid InvoiceId { get; set; }         // legat de factură
        public Guid OrderId { get; set; }         // legat de comandă    
        public string CustomerId { get; set; } = string.Empty;

        public string DeliveryAddress { get; set; } = string.Empty;

        // ex: "Pending", "InProgress", "Delivered"
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; }
    }
}