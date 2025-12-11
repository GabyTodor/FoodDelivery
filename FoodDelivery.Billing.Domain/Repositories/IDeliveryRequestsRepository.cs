using System.Threading.Tasks;
using static FoodDelivery.Billing.Domain.Models.Invoice;

namespace FoodDelivery.Billing.Domain.Repositories
{
    // Repository pentru a scrie în tabelul pe care îl va citi aplicația Delivery
    public interface IDeliveryRequestsRepository
    {
        Task CreateDeliveryRequestAsync(IssuedInvoice invoice);
    }
}