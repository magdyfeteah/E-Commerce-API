using System.Collections.Generic;
using ECommerce.Models.Catalog;
using ECommerce.Models.Orders;

namespace ECommerce.Responses.OrderResponse
{
    public class OrderItemResponse
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal FinalPrice { get; set; }

        public static OrderItemResponse FromModel(OrderItem item)
        {
            var orderItemResponse = new OrderItemResponse
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                DiscountPercentage = item.DiscountPercentage,
                FinalPrice = item.FinalPrice,
            };
            return orderItemResponse;
        }

        public static List<OrderItemResponse> FromModels(List<OrderItem> items)=> items.Select(FromModel).ToList();
    }
}