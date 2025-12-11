using System.Threading.Tasks;
using FoodDelivery.Ordering.API.BillingModels;

namespace FoodDelivery.Ordering.API.Services
{
    public interface IBillingClient
    {
        Task<bool> GenerateInvoiceAsync(BillingGenerateInvoiceRequest request);
    }
}