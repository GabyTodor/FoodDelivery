namespace FoodDelivery.Ordering.Domain.ValueTypes
{
    public record OrderQuantity
    {
        public int Value { get; }

        private OrderQuantity(int value)
        {
            if (value <= 0)
            {
                throw new ArgumentException("Quantity must be positive.", nameof(value));
            }

            Value = value;
        }

        public static bool TryParse(int rawValue, out OrderQuantity? result)
        {
            result = null;

            if (rawValue <= 0)
                return false;

            result = new OrderQuantity(rawValue);
            return true;
        }

        public override string ToString() => Value.ToString();
    }
}