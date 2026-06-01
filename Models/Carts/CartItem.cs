using ECommerce.Data.Configurations;
using ECommerce.Models.Catalog;
using ECommerce.Models.User;

namespace ECommerce.Models.Carts
{
    public class CartItem
    {
        public Guid Id { get; set; }
        public int Quantity { get; set; }
        public Cart Cart { get; set; }
        public Guid CartId { get; set; }
        public Product Product { get; set; }
        public Guid ProductId { get; set; }


    }
}