using ECommerce.Models.Catalog;

namespace ECommerce.Models.User
{
    public class Seller : User
    {
    public string StoreName { get; set; }

    public string StoreDescription { get; set; }

    public string StoreAddress { get; set; }


    public ICollection<Product>? Products { get; set; }
    }
}