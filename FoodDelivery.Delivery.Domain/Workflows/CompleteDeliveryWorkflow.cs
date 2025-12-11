using FoodDelivery.Delivery.Domain.Events;
using FoodDelivery.Delivery.Domain.Models;
using FoodDelivery.Delivery.Domain.Repositories;
using FoodDelivery.Delivery.Domain.ValueTypes;

namespace FoodDelivery.Delivery.Domain.Workflows
{
    public class CompleteDeliveryWorkflow
    {
        private readonly IDeliveryRequestsRepository _repository;

        public CompleteDeliveryWorkflow(IDeliveryRequestsRepository repository)
        {
            _repository = repository;
        }

        public async Task<IDeliveryCompletedEvent> ExecuteAsync(CompleteDeliveryCommand command)
        {
            var id = new DeliveryRequestId(command.DeliveryRequestId);

            // 1. încărcăm DeliveryRequest cu Status = Pending din DB
            var pending = await _repository.LoadPendingByIdAsync(id);
            if (pending is null)
            {
                return new DeliveryCompletedFailedEvent(
                    command.DeliveryRequestId,
                    new[] { "Delivery request not found or not in Pending state." }
                );
            }

            // 2. construim starea Completed
            var completed = new CompletedDeliveryRequest(
                pending.Id,
                pending.InvoiceId,
                pending.OrderId,
                pending.CustomerId,
                pending.DeliveryAddress,
                pending.CreatedAt,
                DateTime.UtcNow
            );

            // 3. salvăm modificările în DB
            await _repository.SaveCompletedAsync(completed);

            // 4. convertim la event
            return completed.ToEvent();
        }
    }
}