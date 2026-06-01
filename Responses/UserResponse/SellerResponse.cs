using ECommerce.Models.Catalog;
using ECommerce.Models.User;

namespace ECommerce.Responses
{
    public class SellerResponse 
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string StoreName { get; set; }

        public string StoreDescription { get; set; }

        public string StoreAddress { get; set; }


        public static SellerResponse FromModel(Seller seller)
        {
            var sellerResponse = new SellerResponse
            {
                Id = seller.Id,
                FullName = seller.FullName,
                Email = seller.Email,
                Role= seller.Role,
                StoreName = seller.StoreName,
                StoreDescription = seller.StoreDescription,
                StoreAddress = seller.StoreAddress,
                
            };
            return sellerResponse;
        }

        public static List<SellerResponse> FromModels(List<Seller> sellers)
        {
            return sellers.Select(FromModel).ToList();
        }
    }
}