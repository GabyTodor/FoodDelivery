namespace FoodDelivery.Delivery.Data.Entities
{
    // mapare directă pe tabela DeliveryRequests din baza FoodDeliveryBilling
    public class DeliveryRequestEntity
    {
        public Guid Id { get; set; }

        public Guid InvoiceId { get; set; }

        public Guid OrderId { get; set; }

        public string CustomerId { get; set; } = string.Empty;

        public string DeliveryAddress { get; set; } = string.Empty;

        // Pending / Completed / Failed (noi acum folosim Pending + Completed)
        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        // coloana asta e opțională; dacă nu o ai încă, poți face:
        // ALTER TABLE DeliveryRequests ADD CompletedAt datetime2 NULL;
        //public DateTime? CompletedAt { get; set; }
    }
}