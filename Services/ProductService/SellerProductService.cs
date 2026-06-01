using ECommerce.Data;
using ECommerce.Enums;
using ECommerce.Extensions;
using ECommerce.Models.Catalog;
using ECommerce.Requests.ProductRequest;
using ECommerce.Responses.ProductResponse;
using ECommerce.Validation.ProductValidator;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Services.ProductService
{
    public class SellerProductService(AppDbContext context)
    {
        private AppDbContext _context { get; set;} = context;

        public async Task<List<ProductResponse>> GetAllProductAsync(Guid sellerId)
        {
            var products = await _context.Products
                            .AsNoTracking()
                            .Include(p => p.Seller)
                            .Include(p=>p.Category)
                            .Where(x=>x.SellerId == sellerId && x.Status == ProductStatus.Approved)
                            .ToListAsync();
            
            return ProductResponse.FromModels(products);
        }

        public async Task<ProductResponse> GetProductById(Guid ProductId , Guid sellerId)
        {
            var product = await _context.Products
                            .AsNoTracking()
                            .Include(p => p.Seller)
                .FirstOrDefaultAsync(p=>p.Id== ProductId && p.SellerId == sellerId)
                ?? throw new KeyNotFoundException($"Product with Id {ProductId} is not found!");
            return ProductResponse.FromModel(product);
        }

        public async Task<ProductResponse> CreateProductAsync(CreateProductRequest request , Guid sellerId)
        {
            var seller = await _context.Sellers.FindAsync(sellerId)
                                ?? throw new KeyNotFoundException("Seller not found!");
            
            var category = await _context.Categories.FirstOrDefaultAsync(
                            c => EF.Functions.Like(c.Name , request.CategoryName))
                            ?? throw new KeyNotFoundException("Category not found!");

            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = request.Name ,
                Description = request.Description,
                Stock = request.Stock.Value,
                UnitPrice = request.UnitPrice.Value,
                DiscountPercentage = request.DiscountPercentage.Value,
                Status = ProductStatus.Pending,
                CategoryId = category.Id,
                SellerId = sellerId
                
            };

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            var createdProduct = await _context.Products
            .Include(p => p.Seller)
            .FirstAsync(p => p.Id == product.Id);
            return ProductResponse.FromModel(createdProduct);
        }

        public async Task UpdateProduct(Guid sellerId , Guid productId , UpdateProductRequest request)
        {
            var product = await _context.Products
                                    .Include(p=>p.Seller)
                                    .FirstOrDefaultAsync(p=>p.Id==productId && p.SellerId == sellerId)
                                        ?? throw new KeyNotFoundException($"Product with Id {productId} is not found!");
            
            product.UpdateForm(request);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteProduct(Guid sellerId,Guid productId)
        {
            var product = await _context.Products
                                    .Include(p=>p.Seller)
                                    .FirstOrDefaultAsync(p=>p.Id==productId && p.SellerId == sellerId)
                                        ?? throw new KeyNotFoundException($"Product with Id {productId} is not found!");
            
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

        }
    }
}