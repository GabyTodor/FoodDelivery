namespace FoodDelivery.Ordering.Data.Models
{
    // corespunde tabelului Customers
    public class CustomerEntity
    {
        public int Id { get; set; }                 // PK
        public string Code { get; set; } = string.Empty; // va fi CustomerId.Value în Domain
        public string Name { get; set; } = string.Empty;
    }
}