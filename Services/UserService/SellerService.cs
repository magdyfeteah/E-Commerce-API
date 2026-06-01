using ECommerce.Data;
using ECommerce.Extensions;
using ECommerce.Models.User;
using ECommerce.Requests;
using ECommerce.Responses;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services
{
    public class SellerService(AppDbContext context) 
    {
        private AppDbContext _context { get;set; } = context;

        public async Task<List<SellerResponse>> GetAllSellersAsync()
        {
            var sellers = await _context.Sellers.ToListAsync();

                    if(!sellers.Any())
                        throw new KeyNotFoundException("Seller list is empty!");

            return SellerResponse.FromModels(sellers);
        }
        public async Task<SellerResponse> GetSellerByIdAsync(Guid sellerId)
        {
            var sellers = await _context.Sellers.FindAsync(sellerId)
                        ?? throw new KeyNotFoundException("Seller with this id is not found!");

            return SellerResponse.FromModel(sellers);
        }

        public async Task<SellerResponse> CreateSellerAsync(CreateSellerRequest request)
        {
            var existingEmail = await _context.Set<User>().AnyAsync(u=> u.Email==request.Email);
            
            if(existingEmail)
                throw new InvalidOperationException("Seller already exists!!");
            var seller = new Seller
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                StoreName = request.StoreName,
                StoreDescription = request.StoreDescription,
                StoreAddress= request.StoreAddress
                };

                await _context.Sellers.AddAsync(seller);
                await _context.SaveChangesAsync();

                return SellerResponse.FromModel(seller);
        }

        public async Task UpdateAsync (UpdateSellerRequest request , Guid sellerId)
        {
            var seller = await _context.Sellers.FindAsync(sellerId)
                            ?? throw new KeyNotFoundException("Seller with this id is not found!");

            seller.UpdateForm(request);
            await _context.SaveChangesAsync();

        }
        public async Task DeleteAsync(Guid sellerId)
        {
            var seller = await _context.Sellers.FindAsync(sellerId)
                            ?? throw new KeyNotFoundException("Seller with this id is not found!");
            
            _context.Sellers.Remove(seller);
            await _context.SaveChangesAsync();
        }
    }
}