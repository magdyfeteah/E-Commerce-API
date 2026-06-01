using ECommerce.Enums;
using ECommerce.Models.Catalog;

namespace ECommerce.Responses.ProductResponse
{
    public  class ProductResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountPercentage { get; set; }
        public decimal FinalPrice { get; set; }
        public int Stock { get; set; }
        public string StoreName { get; set; }
        public ProductStatus Status { get; set; }


        public static ProductResponse FromModel( Product product)
        {
            var productResponse = new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                UnitPrice = product.UnitPrice,
                DiscountPercentage= product.DiscountPercentage,
                FinalPrice= Math.Round(product.UnitPrice - (product.UnitPrice * product.DiscountPercentage /100),2),
                Stock = product.Stock,
                StoreName = product.Seller.StoreName,
                Status = product.Status
            };
            return productResponse;
        }

        public static List<ProductResponse> FromModels(List<Product> products)
        {
            return products.Select(FromModel).ToList();
        }

    }
}