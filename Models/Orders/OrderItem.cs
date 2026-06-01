using ECommerce.Data.Configurations;
using ECommerce.Models.Catalog;

namespace ECommerce.Models.Orders
{
    public class OrderItem
    {
        public Guid Id { get; set; }
        
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal FinalPrice { get; set; }
        public Order Order { get; set; }
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public Product Product { get; set; }

    }
}