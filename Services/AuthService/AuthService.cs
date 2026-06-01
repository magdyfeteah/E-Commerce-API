using ECommerce.Data;
using ECommerce.Models.User;
using ECommerce.Requests.LoginRequest;
using ECommerce.Responses.TokenResponse;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services.AuthService
{
    public class AuthService(AppDbContext context , JwtService.JwtService jwtService)
    {
        private AppDbContext _context { get; set;} = context;
        private JwtService.JwtService _jwtService { get;set ;} = jwtService;

        public async Task<TokenResponse> LoggingAsync(LoginRequest request)
        {
            var user = await _context.Set<User>().FirstOrDefaultAsync(user=>user.Email == request.EmailAddress)??null;

            if (!BCrypt.Net.BCrypt.Verify(request.Password , user.Password))
                return null;
            
            return _jwtService.GenerateTokenAsync(user);

        }
    }
}