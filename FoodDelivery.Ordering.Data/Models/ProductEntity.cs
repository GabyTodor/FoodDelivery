namespace FoodDelivery.Ordering.Data.Models
{
    // corespunde tabelului Products
    public class ProductEntity
    {
        public int Id { get; set; }                 // PK
        public string Code { get; set; } = string.Empty; // ex: FD12345
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }          // preț unitar
        public string QuantityType { get; set; } = string.Empty; // "Unit" / "Kg" etc.
    }
}