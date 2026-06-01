using ECommerce.Data.Configurations;
using ECommerce.Models.Carts;
using ECommerce.Models.Orders;

namespace ECommerce.Models.User
{
    public class Customer : User
    {
        public string Address { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public Cart? Cart { get; set; }
        public ICollection<Order> Orders { get; set; }
    }
}