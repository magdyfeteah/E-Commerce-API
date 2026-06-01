using ECommerce.Models.User;
using ECommerce.Requests;

namespace ECommerce.Extensions
{
        public static class SellerExtensions
    {
        public static void UpdateForm(this Seller seller ,UpdateSellerRequest request )
        {
        
            if (!String.IsNullOrWhiteSpace(request.FullName))
                seller.FullName = request.FullName;

            if (!String.IsNullOrWhiteSpace(request.Email))
                seller.Email = request.Email;

            if (!String.IsNullOrWhiteSpace(request.Password))
                seller.Password = request.Password;

            if (!String.IsNullOrWhiteSpace(request.StoreName))
                seller.StoreName = request.StoreName;

            if (!String.IsNullOrWhiteSpace(request.StoreDescription))
                seller.StoreDescription = request.StoreDescription;

            if (!String.IsNullOrWhiteSpace(request.StoreAddress))
                seller.StoreAddress = request.StoreAddress;


            
        }
    }
}
