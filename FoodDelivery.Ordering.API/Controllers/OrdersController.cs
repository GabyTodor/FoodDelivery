using FoodDelivery.Ordering.API.Models;
using FoodDelivery.Ordering.Domain.Models;
using FoodDelivery.Ordering.Domain.Workflows;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using FoodDelivery.Ordering.API.Services;
using FoodDelivery.Ordering.Domain.Repositories;
using static FoodDelivery.Ordering.Domain.Models.OrderPlacedEvent;
using FoodDelivery.Ordering.API.BillingModels;     // <— important
using System.Linq;

namespace FoodDelivery.Ordering.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly ILogger<OrdersController> _logger;
        private readonly PlaceOrderWorkflow _workflow;
        private readonly IProductsRepository _productsRepository;
        private readonly IBillingClient _billingClient;

        public OrdersController(
            PlaceOrderWorkflow workflow,
            IProductsRepository productsRepository,
            IBillingClient billingClient,
            ILogger<OrdersController> logger)
        {
            _workflow = workflow;
            _productsRepository = productsRepository;
            _billingClient = billingClient;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] InputOrder input)
        {
            if (input == null)
            {
                return BadRequest("Request body is required.");
            }

            // DTO -> Command
            var command = input.ToCommand();

            // Rulăm workflow-ul DDD
            IOrderPlacedEvent result = await _workflow.ExecuteAsync(command);

            // Interpretăm rezultatul
            return result switch
            {
                OrderPlacedSucceededEvent e => await HandleSuccessAsync(e, command),
                OrderPlacedFailedEvent e => BadRequest(e.Reasons),
                _ => StatusCode(500, "Unexpected workflow result.")
            };
        }

        private async Task<IActionResult> HandleSuccessAsync(
            OrderPlacedSucceededEvent @event,
            PlaceOrderCommand command)
        {
            // 1. luăm codurile de produs din comandă
            var productCodes = command.InputOrderLines
                .Select(l => l.ProductCode)
                .Distinct()
                .ToList();

            // 2. citim produsele existente din DB (Code + UnitPrice)
            var products = await _productsRepository.GetExistingProductsAsync(productCodes);

             // 3. facem dicționar: cod → preț (decimal)
            var priceByCode = products.ToDictionary(
                p => p.Code.Value,        // FoodProductCode -> string
                p => p.UnitPrice.Value    // Money -> decimal
            );

            // 4. construim request pentru Billing
            var invoiceRequest = new BillingGenerateInvoiceRequest
            {
                OrderId = @event.OrderId.ToString(),
                CustomerId = @event.CustomerId,
                BillingAddress = @event.DeliveryAddress,
                VatPercentage = 19m
            };

            foreach (var line in command.InputOrderLines)
            {
                if (!priceByCode.TryGetValue(line.ProductCode, out var unitPrice))
                {
                    // nu ar trebui să se întâmple (deja ai validat produsele în workflow),
                    // dar dacă totuși lipsește, logăm și sărim peste linie
                    _logger.LogWarning(
                        "No price found for product {ProductCode} when generating invoice for order {OrderId}",
                        line.ProductCode, @event.OrderId);
                    continue;
                }

                invoiceRequest.Lines.Add(new BillingInvoiceLineDto
                {
                    ProductCode = line.ProductCode,
                    // nu avem numele produsului în repository, putem folosi codul ca "nume"
                    ProductName = line.ProductCode,
                    Quantity = line.Quantity,
                    UnitPrice = unitPrice
                });
            }

            // 5. apelăm Billing.API (cu retry via Polly, configurat în Program.cs)
            bool invoiceOk = await _billingClient.GenerateInvoiceAsync(invoiceRequest);
            if (!invoiceOk)
            {
                _logger.LogWarning("Order {OrderId}: invoice generation failed in Billing.API", @event.OrderId);
                // poți lăsa răspunsul 200 către client, depinde cum vrei să prezinți scenariul
            }

            // 6. răspunsul către client rămâne la fel ca înainte
            return Ok(new
            {
                @event.OrderId,
                @event.CustomerId,
                @event.DeliveryAddress,
                @event.TotalPrice,
                @event.PlacedDate
            });
        }

    }
}
