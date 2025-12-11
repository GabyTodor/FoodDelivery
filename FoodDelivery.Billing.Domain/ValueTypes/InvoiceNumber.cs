namespace FoodDelivery.Billing.Domain.ValueTypes
{
    public record InvoiceNumber
    {
        public string Value { get; }

        public InvoiceNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Invoice number cannot be empty.", nameof(value));
            }

            // NU mai verificăm cu Regex, acceptăm orice string non-gol.
            Value = value.Trim();
        }

        public override string ToString() => Value;
    }
}