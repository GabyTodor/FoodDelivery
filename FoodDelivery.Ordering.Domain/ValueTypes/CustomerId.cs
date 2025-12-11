namespace FoodDelivery.Ordering.Domain.ValueTypes
{
    public record CustomerId
    {
        public string Value { get; }

        public CustomerId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("CustomerId cannot be empty.", nameof(value));
            }

            Value = value.Trim();
        }

        public override string ToString() => Value;
    }
}