namespace FoodDelivery.Ordering.Domain.ValueTypes
{
    public record Money
    {
        public decimal Value { get; }

        public Money(decimal value)
        {
            if (value < 0)
            {
                throw new ArgumentException("Money cannot be negative.", nameof(value));
            }

            Value = value;
        }

        public static Money operator +(Money left, Money right)
            => new(left.Value + right.Value);

        public override string ToString() => $"{Value:0.00} RON";
    }
}