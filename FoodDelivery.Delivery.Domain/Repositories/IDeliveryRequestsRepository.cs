using FoodDelivery.Delivery.Domain.Models;
using FoodDelivery.Delivery.Domain.ValueTypes;

namespace FoodDelivery.Delivery.Domain.Repositories
{
    public interface IDeliveryRequestsRepository
    {
        /// <summary>
        /// Încarcă un DeliveryRequest în starea Pending după Id.
        /// Dacă nu există sau nu e Pending, întoarce null.
        /// </summary>
        Task<PendingDeliveryRequest?> LoadPendingByIdAsync(DeliveryRequestId id);

        /// <summary>
        /// Salvează rezultatul unei livrări completate (update în tabel).
        /// </summary>
        Task SaveCompletedAsync(CompletedDeliveryRequest delivery);
    }
}