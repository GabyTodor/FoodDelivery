namespace FoodDelivery.Delivery.Domain.ValueTypes
{
    public record DeliveryRequestId
    {
        public Guid Value { get; }

        public DeliveryRequestId(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("DeliveryRequestId cannot be empty.", nameof(value));

            Value = value;
        }

        public override string ToString() => Value.ToString();
    }
}