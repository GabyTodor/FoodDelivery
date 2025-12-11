using System.Collections.Generic;
using System.Linq;
using FoodDelivery.Ordering.Domain.Models;
using FoodDelivery.Ordering.Domain.ValueTypes;
using static FoodDelivery.Ordering.Domain.Models.FoodOrder;

namespace FoodDelivery.Ordering.Domain.Operations
{
    internal sealed class ValidateOrderOperation : OrderOperation
    {
        private readonly Func<CustomerId, bool> _checkCustomerExists;
        private readonly Func<FoodProductCode, bool> _checkProductExists;

        internal ValidateOrderOperation(
            Func<CustomerId, bool> checkCustomerExists,
            Func<FoodProductCode, bool> checkProductExists)
        {
            _checkCustomerExists = checkCustomerExists;
            _checkProductExists  = checkProductExists;
        }

        protected override IOrder OnUnvalidated(UnvalidatedOrder unvalidatedOrder)
        {
            var validationErrors = new List<string>();

            // client
            CustomerId? customerId = null;
            if (string.IsNullOrWhiteSpace(unvalidatedOrder.CustomerId))
            {
                validationErrors.Add("CustomerId is required.");
            }
            else
            {
                customerId = new CustomerId(unvalidatedOrder.CustomerId);
                if (!_checkCustomerExists(customerId))
                {
                    validationErrors.Add($"Customer '{customerId.Value}' not found.");
                }
            }

            // adresă
            DeliveryAddress? address = null;
            if (string.IsNullOrWhiteSpace(unvalidatedOrder.DeliveryAddress))
            {
                validationErrors.Add("Delivery address is required.");
            }
            else
            {
                address = new DeliveryAddress(unvalidatedOrder.DeliveryAddress);
            }

            var validatedLines = new List<ValidatedOrderLine>();

            foreach (var line in unvalidatedOrder.Lines)
            {
                var currentErrors = new List<string>();

                FoodProductCode? productCode = null;
                if (!FoodProductCode.TryParse(line.ProductCode, out productCode) || productCode is null)
                {
                    currentErrors.Add($"Invalid product code ({line.ProductCode}).");
                }

                OrderQuantity? quantity = null;
                if (!OrderQuantity.TryParse(line.Quantity, out quantity) || quantity is null)
                {
                    currentErrors.Add($"Invalid quantity for product {line.ProductCode} ({line.Quantity}).");
                }

                if (productCode is not null && !_checkProductExists(productCode))
                {
                    currentErrors.Add($"Product not found ({productCode.Value}).");
                }

                if (!currentErrors.Any() && productCode is not null && quantity is not null)
                {
                    validatedLines.Add(new ValidatedOrderLine(productCode, quantity));
                }
                else
                {
                    validationErrors.AddRange(currentErrors);
                }
            }

            if (validationErrors.Any() || customerId is null || address is null)
            {
                return new InvalidOrder(unvalidatedOrder, validationErrors);
            }

            return new ValidatedOrder(customerId, address, validatedLines.AsReadOnly());
        }
    }
}
