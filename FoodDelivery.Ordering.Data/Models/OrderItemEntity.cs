namespace FoodDelivery.Ordering.Data.Models
{
    // corespunde tabelului OrderItem
    public class OrderItemEntity
    {
        public int Id { get; set; }                 // PK

        // FK spre Orders
        public Guid OrderId { get; set; }
        public OrderEntity? Order { get; set; }

        // FK spre Products
        public int ProductId { get; set; }
        public ProductEntity? Product { get; set; }

        public int Quantity { get; set; }
    }
}