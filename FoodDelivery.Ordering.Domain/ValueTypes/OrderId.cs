namespace FoodDelivery.Ordering.Domain.ValueTypes
{
    public record OrderId
    {
        public Guid Value { get; }

        private OrderId(Guid value)
        {
            Value = value;
        }

        public static OrderId New() => new(Guid.NewGuid());

        public override string ToString() => Value.ToString();
    }
}