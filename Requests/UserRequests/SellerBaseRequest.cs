using ECommerce.Models.Catalog;
using ECommerce.Requests.UserRequests;

namespace ECommerce.Requests
{
    public class SellerBaseRequest : UserBaseRequest
    {
        public string? StoreName { get; set; }
        public string? StoreDescription { get; set; }
        public string? StoreAddress { get; set; }
    }

    public class CreateSellerRequest : SellerBaseRequest
    {
        
    }
    public class UpdateSellerRequest : SellerBaseRequest
    {
        
    }
}