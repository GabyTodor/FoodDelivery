namespace FoodDelivery.Ordering.API.Models;

public class InputOrderLine
{
    public string ProductCode { get; set; } = string.Empty;
    public int Quantity { get; set; }
}