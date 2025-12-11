using System;
using FoodDelivery.Ordering.Domain.Models;
using static FoodDelivery.Ordering.Domain.Models.FoodOrder;

namespace FoodDelivery.Ordering.Domain.Operations
{
    public class InvalidOrderStateException : Exception
    {
        public InvalidOrderStateException(string state)
            : base($"State {state} not implemented")
        {
        }
    }

    internal abstract class OrderOperation<TState> : DomainOperation<IOrder, TState, IOrder>
        where TState : class?
    {
        public override IOrder Transform(IOrder order, TState? state) => order switch
        {
            UnvalidatedOrder unvalidated => OnUnvalidated(unvalidated, state),
            ValidatedOrder valid         => OnValidated(valid, state),
            InvalidOrder invalid         => OnInvalid(invalid, state),
            CalculatedOrder calculated   => OnCalculated(calculated, state),
            PlacedOrder placed           => OnPlaced(placed, state),
            _ => throw new InvalidOrderStateException(order.GetType().Name)
        };

        protected virtual IOrder OnUnvalidated(UnvalidatedOrder order, TState? state) => order;
        protected virtual IOrder OnValidated(ValidatedOrder order, TState? state) => order;
        protected virtual IOrder OnInvalid(InvalidOrder order, TState? state) => order;
        protected virtual IOrder OnCalculated(CalculatedOrder order, TState? state) => order;
        protected virtual IOrder OnPlaced(PlacedOrder order, TState? state) => order;
    }

    internal abstract class OrderOperation : OrderOperation<object>
    {
        internal IOrder Transform(IOrder order) => Transform(order, null);

        protected sealed override IOrder OnUnvalidated(UnvalidatedOrder order, object? state)
            => OnUnvalidated(order);

        protected sealed override IOrder OnValidated(ValidatedOrder order, object? state)
            => OnValidated(order);

        protected sealed override IOrder OnInvalid(InvalidOrder order, object? state)
            => OnInvalid(order);

        protected sealed override IOrder OnCalculated(CalculatedOrder order, object? state)
            => OnCalculated(order);

        protected sealed override IOrder OnPlaced(PlacedOrder order, object? state)
            => OnPlaced(order);

        protected virtual IOrder OnUnvalidated(UnvalidatedOrder order) => order;
        protected virtual IOrder OnValidated(ValidatedOrder order) => order;
        protected virtual IOrder OnInvalid(InvalidOrder order) => order;
        protected virtual IOrder OnCalculated(CalculatedOrder order) => order;
        protected virtual IOrder OnPlaced(PlacedOrder order) => order;
    }
}
