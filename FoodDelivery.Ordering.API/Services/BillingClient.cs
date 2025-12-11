using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FoodDelivery.Ordering.API.BillingModels;
using Microsoft.Extensions.Logging;

namespace FoodDelivery.Ordering.API.Services
{
    public class BillingClient : IBillingClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<BillingClient> _logger;

        public BillingClient(HttpClient httpClient, ILogger<BillingClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<bool> GenerateInvoiceAsync(BillingGenerateInvoiceRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("/Invoices", request);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Invoice generated successfully for order {OrderId}", request.OrderId);
                return true;
            }

            var errorBody = await response.Content.ReadAsStringAsync();
            _logger.LogWarning("Failed to generate invoice for order {OrderId}. Status: {Status}. Body: {Body}",
                request.OrderId, response.StatusCode, errorBody);

            return false;
        }
    }
}