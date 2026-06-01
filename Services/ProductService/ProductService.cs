using ECommerce.Data;
using ECommerce.Enums;
using ECommerce.Responses.ProductResponse;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Services.ProductService
{
    public class ProductService(AppDbContext context)
    {
        private AppDbContext _context { get; set;} = context;

        public async Task<PagedResponse<ProductResponse>> GetProductsAsync(string? categoryName  , int pageNumber, int pageSize)
        {
            pageNumber = pageNumber <=0 ? 1: pageNumber;
            pageSize = pageSize <= 0 ? 10 : Math.Min(pageSize , 10);

            var query =  _context.Products.Include(p => p.Seller)
                                            .Include(p => p.Category)
                                            .Where(p => p.Status == ProductStatus.Approved)
                                            .AsQueryable();
            if (!String.IsNullOrWhiteSpace(categoryName))
            {
                query= query.Where(p=>p.Category.Name == categoryName);
            }
            var totalCount = await query.CountAsync();
            var products = await query.Skip((pageNumber-1)* pageSize).Take(pageSize).ToListAsync();
            return new PagedResponse<ProductResponse>
            {
                TotalCount = totalCount ,
                PageNumber = pageNumber ,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Items = ProductResponse.FromModels(products)
            };
        }

        public async Task<ProductResponse> GetProductById(Guid productId)
        {
            var product = await _context.Products
                            .AsNoTracking()
                            .Include(p=>p.Seller)
                            .Include(p=>p.Category)
                            .FirstOrDefaultAsync(p=>p.Id==productId && p.Status== ProductStatus.Approved)
                            ?? throw new KeyNotFoundException($"Product with this id: {productId} is not found!");
            return ProductResponse.FromModel(product);
        }
    }
}