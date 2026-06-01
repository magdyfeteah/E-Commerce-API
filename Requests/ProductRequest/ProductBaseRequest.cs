using ECommerce.Models.Catalog;

namespace ECommerce.Requests.ProductRequest
{
    public class ProductBaseRequest
    {
        public string? Name { get; set; }
        public string? Description { get; set; }

        public decimal? UnitPrice { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public int? Stock { get; set; }
        public string? CategoryName { get; set; }
    }

    public class CreateProductRequest : ProductBaseRequest
    {
        
    }
    public class UpdateProductRequest : ProductBaseRequest
    {
        
    }
}