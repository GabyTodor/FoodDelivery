namespace FoodDelivery.Billing.Domain.ValueTypes
{
    public record InvoiceId
    {
        public Guid Value { get; }

        private InvoiceId(Guid value)
        {
            Value = value;
        }

        public static InvoiceId New() => new(Guid.NewGuid());

        public override string ToString() => Value.ToString();
    }
}