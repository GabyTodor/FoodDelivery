using System.Threading.Tasks;
using FoodDelivery.Billing.API.Models;
using FoodDelivery.Billing.Domain.Events;
using FoodDelivery.Billing.Domain.Workflows;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using static FoodDelivery.Billing.Domain.Events.InvoiceGeneratedEvent;

namespace FoodDelivery.Billing.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly ILogger<InvoicesController> _logger;
        private readonly GenerateInvoiceWorkflow _workflow;

        public InvoicesController(
            ILogger<InvoicesController> logger,
            GenerateInvoiceWorkflow workflow)
        {
            _logger = logger;
            _workflow = workflow;
        }

        [HttpPost]
        public async Task<IActionResult> GenerateInvoice([FromBody] GenerateInvoiceRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request body is required.");
            }

            if (request.Lines == null || request.Lines.Count == 0)
            {
                return BadRequest("Invoice must contain at least one line.");
            }

            // DTO -> Command
            var command = request.ToCommand();

            // Rulează workflow-ul DDD
            IInvoiceGeneratedEvent result = await _workflow.ExecuteAsync(command);

            // Interpretează evenimentul
            return result switch
            {
                InvoiceGeneratedSucceededEvent e => Ok(new
                {
                    e.InvoiceId,
                    e.InvoiceNumber,
                    e.OrderId,
                    e.CustomerId,
                    e.Total,
                    e.IssuedDate
                }),
                InvoiceGeneratedFailedEvent e => BadRequest(e.Reasons),
                _ => StatusCode(500, "Unexpected invoice workflow result.")
            };
        }
    }
}