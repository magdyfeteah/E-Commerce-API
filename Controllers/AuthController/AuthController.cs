using ECommerce.Models.User;
using ECommerce.Requests;
using ECommerce.Requests.LoginRequest;
using ECommerce.Services;
using ECommerce.Services.AuthService;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers.AuthController
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(AuthService authService ,SellerService sellerService ,CustomerService customerService) : ControllerBase
    {
        private readonly AuthService _authService = authService;
        private readonly SellerService _sellerService = sellerService;
        private readonly CustomerService _customerService = customerService;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
             var response = await _authService.LoggingAsync(request);
             if (response == null)
                return Unauthorized("Invalid email or password!");

                return Ok(response);
        }

        [HttpPost("register-customer")]
        public async Task<IActionResult> Post([FromBody] CreateCustomerRequest request)
        {
            if (!ModelState.IsValid)
            return BadRequest(ModelState);
            var response = await _customerService.CreateCustomerAsync(request);
            var token  = await _authService.LoggingAsync(new LoginRequest
            {
                EmailAddress = request.Email,
                Password = request.Password
            });
                if (token is null)
            {
                return StatusCode(500,
                    "User created but token generation failed.");
            }
            return Ok(new{ accessToken = token.AccessToken,
                            refreshToken = token.RefreshToken,
                            expiresAt = token.TimeExpires,
                            customer = response});
        }
        [HttpPost("register-seller")]
        public async Task<IActionResult> PostSeller([FromBody] CreateSellerRequest request)
        {
            if (!ModelState.IsValid)
            return BadRequest(ModelState);
            var response = await _sellerService.CreateSellerAsync(request);
            var token  = await _authService.LoggingAsync(new LoginRequest
            {
                EmailAddress = request.Email,
                Password = request.Password
            });
                if (token is null)
            {
                return StatusCode(500,
                    "User created but token generation failed.");
            }
            return Ok(new{ accessToken = token.AccessToken,
                            refreshToken = token.RefreshToken,
                            expiresAt = token.TimeExpires,
                            seller = response});

        }
    }
}