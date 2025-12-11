namespace FoodDelivery.Ordering.API.Models;

public class InputOrder
{
    public string CustomerCode { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public List<InputOrderLine> Lines { get; set; } = new();
}