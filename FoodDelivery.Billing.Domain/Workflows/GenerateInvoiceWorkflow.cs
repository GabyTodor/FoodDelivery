using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FoodDelivery.Billing.Domain.Events;
using FoodDelivery.Billing.Domain.Models;
using FoodDelivery.Billing.Domain.Operations;
using FoodDelivery.Billing.Domain.Repositories;
using Microsoft.Extensions.Logging;
using static FoodDelivery.Billing.Domain.Events.InvoiceGeneratedEvent;
using static FoodDelivery.Billing.Domain.Models.Invoice;

namespace FoodDelivery.Billing.Domain.Workflows
{
    public class GenerateInvoiceWorkflow
    {
        private readonly IInvoicesRepository _invoicesRepository;
        private readonly IDeliveryRequestsRepository _deliveryRequestsRepository;
        private readonly ILogger<GenerateInvoiceWorkflow> _logger;

        public GenerateInvoiceWorkflow(
            IInvoicesRepository invoicesRepository,
            IDeliveryRequestsRepository deliveryRequestsRepository,
            ILogger<GenerateInvoiceWorkflow> logger)
        {
            _invoicesRepository = invoicesRepository;
            _deliveryRequestsRepository = deliveryRequestsRepository;
            _logger = logger;
        }

        public async Task<IInvoiceGeneratedEvent> ExecuteAsync(GenerateInvoiceCommand command)
        {
            try
            {
                // 1. Construim UnvalidatedInvoice din command
                var unvalidated = new UnvalidatedInvoice(
                    command.Lines,
                    command.CustomerId,
                    command.BillingAddress,
                    command.VatPercentage,
                    command.OrderId);

                // 2. Workflow de domeniu (fără acces la DB)
                IInvoice invoice = ExecuteBusinessLogic(unvalidated);

                // 3. Salvăm factura + creăm cerere de livrare
                if (invoice is IssuedInvoice issued)
                {
                    await _invoicesRepository.SaveIssuedInvoiceAsync(issued);
                    await _deliveryRequestsRepository.CreateDeliveryRequestAsync(issued);
                }

                // 4. Convertim la eveniment
                return invoice.ToEvent();
            }
            catch (Exception ex)
            {
                // TEMPORAR pentru debug: expune mesajul real
                return new InvoiceGeneratedFailedEvent(ex.Message);
            }
        }

        private static IInvoice ExecuteBusinessLogic(UnvalidatedInvoice unvalidated)
        {
            IInvoice invoice = new ValidateInvoiceOperation().Transform(unvalidated);
            invoice = new CalculateInvoiceTotalsOperation().Transform(invoice);
            invoice = new IssueInvoiceOperation(() => DateTime.Now).Transform(invoice);
            return invoice;
        }
    }
}
