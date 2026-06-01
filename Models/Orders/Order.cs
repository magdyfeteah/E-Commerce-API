using System.Transactions;
using ECommerce.Enums;
using ECommerce.Models.User;

namespace ECommerce.Models.Orders
{
    public class Order
    {
        public Guid Id { get; set; }
        public decimal TotalAmount { get; set; }
        public long? TransactionId { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public Customer Customer { get; set; }
        public Guid CustomerId { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }
    }
}