using FoodDelivery.Billing.Domain.Models;
using System;
using static FoodDelivery.Billing.Domain.Models.Invoice;

namespace FoodDelivery.Billing.Domain.Operations
{
    public class InvalidInvoiceStateException : Exception
    {
        public InvalidInvoiceStateException(string state)
            : base($"State {state} not implemented")
        {
        }
    }

    internal abstract class InvoiceOperation<TState> : DomainOperation<IInvoice, TState, IInvoice>
        where TState : class?
    {
        public override IInvoice Transform(IInvoice invoice, TState? state) => invoice switch
        {
            UnvalidatedInvoice u => OnUnvalidated(u, state),
            ValidatedInvoice v   => OnValidated(v, state),
            InvalidInvoice i     => OnInvalid(i, state),
            CalculatedInvoice c  => OnCalculated(c, state),
            IssuedInvoice s      => OnIssued(s, state),
            _ => throw new InvalidInvoiceStateException(invoice.GetType().Name)
        };

        protected virtual IInvoice OnUnvalidated(UnvalidatedInvoice invoice, TState? state) => invoice;
        protected virtual IInvoice OnValidated(ValidatedInvoice invoice, TState? state) => invoice;
        protected virtual IInvoice OnInvalid(InvalidInvoice invoice, TState? state) => invoice;
        protected virtual IInvoice OnCalculated(CalculatedInvoice invoice, TState? state) => invoice;
        protected virtual IInvoice OnIssued(IssuedInvoice invoice, TState? state) => invoice;
    }

    internal abstract class InvoiceOperation : InvoiceOperation<object>
    {
        internal IInvoice Transform(IInvoice invoice) => Transform(invoice, null);

        protected sealed override IInvoice OnUnvalidated(UnvalidatedInvoice invoice, object? state)
            => OnUnvalidated(invoice);

        protected sealed override IInvoice OnValidated(ValidatedInvoice invoice, object? state)
            => OnValidated(invoice);

        protected sealed override IInvoice OnInvalid(InvalidInvoice invoice, object? state)
            => OnInvalid(invoice);

        protected sealed override IInvoice OnCalculated(CalculatedInvoice invoice, object? state)
            => OnCalculated(invoice);

        protected sealed override IInvoice OnIssued(IssuedInvoice invoice, object? state)
            => OnIssued(invoice);

        protected virtual IInvoice OnUnvalidated(UnvalidatedInvoice invoice) => invoice;
        protected virtual IInvoice OnValidated(ValidatedInvoice invoice) => invoice;
        protected virtual IInvoice OnInvalid(InvalidInvoice invoice) => invoice;
        protected virtual IInvoice OnCalculated(CalculatedInvoice invoice) => invoice;
        protected virtual IInvoice OnIssued(IssuedInvoice invoice) => invoice;
    }
}
