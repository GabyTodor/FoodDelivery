using FoodDelivery.Delivery.Data;
using FoodDelivery.Delivery.Domain.Events;
using FoodDelivery.Delivery.Domain.Workflows;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Delivery.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DeliveriesController : ControllerBase
    {
        private readonly CompleteDeliveryWorkflow _workflow;
        private readonly DeliveryDbContext _context;
        private readonly ILogger<DeliveriesController> _logger;

        public DeliveriesController(
            CompleteDeliveryWorkflow workflow,
            DeliveryDbContext context,
            ILogger<DeliveriesController> logger)
        {
            _workflow = workflow;
            _context = context;
            _logger = logger;
        }
        /// Marchează o cerere de livrare ca fiind completă.

        [HttpPost("{id:guid}/complete")]
        public async Task<IActionResult> Complete(Guid id)
        {
            var command = new CompleteDeliveryCommand(id);

            IDeliveryCompletedEvent result = await _workflow.ExecuteAsync(command);

            return result switch
            {
                DeliveryCompletedSucceededEvent e => Ok(new
                {
                    e.DeliveryRequestId,
                    e.OrderId,
                    e.CustomerId,
                    e.DeliveryAddress,
                    e.CompletedAt
                }),
                DeliveryCompletedFailedEvent e => BadRequest(e.Reasons),
                _ => StatusCode(500, "Unexpected delivery result.")
            };
        }
        
        // (Opțional) Vezi starea unui DeliveryRequest direct din DB.
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var entity = await _context.DeliveryRequests
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity is null)
            {
                return NotFound();
            }

            return Ok(new
            {
                entity.Id,
                entity.InvoiceId,
                entity.OrderId,
                entity.CustomerId,
                entity.DeliveryAddress,
                entity.Status,
                entity.CreatedAt
            });
        }
    }
}
