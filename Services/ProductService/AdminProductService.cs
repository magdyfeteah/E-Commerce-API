using ECommerce.Data;
using ECommerce.Responses.ProductResponse;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services.ProductService
{
    public class AdminProductService(AppDbContext context)
    {
        private AppDbContext _context { get; set;} = context;

        public async Task<List<ProductResponse>> GetPendingProductsAsync()
        {
            var products = await _context.Products
                            .AsNoTracking()
                            .Include(p=>p.Seller)
                            .Include(p=>p.Category)
                            .Where(p=>p.Status== Enums.ProductStatus.Pending)
                            .ToListAsync();

            return ProductResponse.FromModels(products);
        }
        public async Task<List<ProductResponse>> GetApprovedProductAsync()
        {
            var products = await _context.Products
                            .AsNoTracking()
                            .Include(p=>p.Seller)
                            .Include(p=>p.Category)
                            .Where(p=>p.Status== Enums.ProductStatus.Approved)
                            .ToListAsync();

            return ProductResponse.FromModels(products);
        }
        public async Task<List<ProductResponse>> GetRejectedProductAsync()
        {
            var products = await _context.Products
                            .AsNoTracking()
                            .Include(p=>p.Seller)
                            .Include(p=>p.Category)
                            .Where(p=>p.Status== Enums.ProductStatus.Rejected)
                            .ToListAsync();

            return ProductResponse.FromModels(products);
        }

        public async Task<ProductResponse> ApproveProductAsync(Guid productId)
        {
            var product = await _context.Products
                                .Include(p => p.Seller)
                                .Include(p => p.Category)
                                .FirstOrDefaultAsync(p=>p.Id == productId)
                                ?? throw new KeyNotFoundException($"Product with this id: {productId} is not found!");

            product.Status = Enums.ProductStatus.Approved;
            await _context.SaveChangesAsync();
            return ProductResponse.FromModel(product);
        }
        public async Task<ProductResponse> RejectProductAsync(Guid productId)
        {
            var product = await _context.Products
                                .Include(p => p.Seller)
                                .Include(p => p.Category)
                                .FirstOrDefaultAsync(p=>p.Id == productId)
                                ?? throw new KeyNotFoundException($"Product with this id: {productId} is not found!");

            product.Status = Enums.ProductStatus.Rejected;
            await _context.SaveChangesAsync();
            return ProductResponse.FromModel(product);
        }
        
    }
}