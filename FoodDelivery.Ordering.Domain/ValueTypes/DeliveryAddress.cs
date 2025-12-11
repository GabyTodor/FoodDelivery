namespace FoodDelivery.Ordering.Domain.ValueTypes
{
    public record DeliveryAddress
    {
        public string Value { get; }

        public DeliveryAddress(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Delivery address cannot be empty.", nameof(value));
            }

            Value = value.Trim();
        }

        public override string ToString() => Value;
    }
}