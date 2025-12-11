using System;
using System.Collections.Generic;

namespace FoodDelivery.Ordering.Data.Models
{
    // corespunde tabelului Orders
    public class OrderEntity
    {
        public Guid Id { get; set; }                // folosim Guid = OrderId.Value
        public DateTime Date { get; set; }
        public string DeliveryAddress { get; set; } = string.Empty;

        // FK spre Customers
        public int CustomerId { get; set; }
        public CustomerEntity? Customer { get; set; }

        public ICollection<OrderItemEntity> Items { get; set; } = new List<OrderItemEntity>();
    }
}