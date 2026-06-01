using ECommerce.Models.Catalog;
using ECommerce.Models.User;

namespace ECommerce.Models.Carts
{
    public class Cart
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; }
        public ICollection<CartItem> CartItems { get; set; }
        
    }
}