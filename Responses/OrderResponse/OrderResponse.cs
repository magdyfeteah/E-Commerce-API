using ECommerce.Enums;
using ECommerce.Models.Orders;
using ECommerce.Models.User;

namespace ECommerce.Responses.OrderResponse
{
    public class OrderResponse
    {
        public Guid Id { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid CustomerId { get; set; }
        public ICollection<OrderItemResponse> OrderItems { get; set; }

        public static OrderResponse FromModel (Order order)
        {
            var orderResponse = new OrderResponse
            {
                Id = order.Id,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                CustomerId  = order.CustomerId,
                OrderItems = OrderItemResponse.FromModels(order.OrderItems.ToList())
            };

            return orderResponse;
        }

        public static List<OrderResponse> FromModels (List<Order> orders) => orders.Select(FromModel).ToList();

    }
}