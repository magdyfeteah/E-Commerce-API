using ECommerce.Requests;
using ECommerce.Responses;
using ECommerce.Services;
using ECommerce.Services.UserService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("internal/admin")]
    public class InternalAdminController(AdminService service , IConfiguration configuration) : ControllerBase
    {
        private readonly AdminService _adminService  = service;
        private readonly string _secretKey = configuration["InternalSettings:Key"]!;


        [HttpPost("create")]
        public async Task<IActionResult> Create(
            [FromHeader(Name = "x-internal-key")] string key,
            [FromBody] CreateAdminRequest request)
        {
        
            if (key != _secretKey)
                return Unauthorized("Invalid internal key");

            var result = await _adminService.CreateAdminAsync(request);

            return Ok(result);
        }
    }
}