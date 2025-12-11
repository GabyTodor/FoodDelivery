using System.Text.RegularExpressions;

namespace FoodDelivery.Ordering.Domain.ValueTypes
{
    public record FoodProductCode
    {
        public const string Pattern = "^FD[0-9]{5}$"; // ex: FD12345
        private static readonly Regex ValidPattern = new(Pattern);

        public string Value { get; }

        private FoodProductCode(string value)
        {
            if (!ValidPattern.IsMatch(value))
            {
                throw new ArgumentException("Invalid food product code.", nameof(value));
            }

            Value = value;
        }

        public static bool TryParse(string stringValue, out FoodProductCode? result)
        {
            result = null;

            if (string.IsNullOrWhiteSpace(stringValue))
                return false;

            if (!ValidPattern.IsMatch(stringValue))
                return false;

            result = new FoodProductCode(stringValue);
            return true;
        }

        public override string ToString() => Value;
        
        public static FoodProductCode FromString(string value)
        {
            if (!TryParse(value, out var result) || result is null)
            {
                throw new ArgumentException("Invalid food product code from database.", nameof(value));
            }

            return result;
        }

    }
}