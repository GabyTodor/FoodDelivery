using System.Threading.Tasks;
using static FoodDelivery.Billing.Domain.Models.Invoice;

namespace FoodDelivery.Billing.Domain.Repositories
{
    public interface IInvoicesRepository
    {
        Task SaveIssuedInvoiceAsync(IssuedInvoice invoice);
    }
}