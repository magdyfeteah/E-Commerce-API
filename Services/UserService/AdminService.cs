using ECommerce.Data;
using ECommerce.Models.User;
using ECommerce.Requests;
using ECommerce.Responses;

namespace ECommerce.Services.UserService
{
    public class AdminService(AppDbContext context)
    {
        private AppDbContext _context { get; set;} = context;
        public async Task<AdminResponse> CreateAdminAsync(CreateAdminRequest request)
        {
            var admin = new Admin
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            };
            await _context.Admins.AddAsync(admin);
            await _context.SaveChangesAsync();

            return AdminResponse.FromModel(admin);
        }

    }
}