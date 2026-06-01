using ECommerce.Data.Configurations;
using ECommerce.Enums;
using ECommerce.Models.Carts;
using ECommerce.Models.Catalog;
using ECommerce.Models.Orders;
using ECommerce.Models.User;

namespace ECommerce.Models.Catalog
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Stock { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercentage { get; set; }
        public ProductStatus Status { get; set; }
        public Category Category { get; set; }
        public Guid CategoryId { get; set; }
        public Guid SellerId { get; set; }
        public Seller Seller { get; set; }
        public ICollection<CartItem> CartItems { get; set; }
        public ICollection<OrderItem> OrderItems {get; set;}
    
    }
}