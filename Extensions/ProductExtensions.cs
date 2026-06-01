using ECommerce.Models.Catalog;
using ECommerce.Requests.ProductRequest;

namespace ECommerce.Extensions
{
    public static class ProductExtensions
    {   
        public static void UpdateForm(this Product product , UpdateProductRequest request)
        {
            if (String.IsNullOrWhiteSpace(request.Name))
                product.Name = request.Name;
            
            if (String.IsNullOrWhiteSpace(request.Description))
                product.Description = request.Description;
            
            if (request.UnitPrice.HasValue)
            {
                product.UnitPrice = request.UnitPrice.Value;
            }
            if (request.DiscountPercentage.HasValue)
            {
                product.DiscountPercentage = request.DiscountPercentage.Value;
            }
            if (request.Stock.HasValue)
            {
                product.Stock = request.Stock.Value;
            }
            if (String.IsNullOrWhiteSpace(request.CategoryName))
            {
                product.Category.Name = request.CategoryName;
            }
        }
    }
}