using System;
using ECommerce.Services.ProductService;
using ECommerce.Services.UserService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers.UserController
{   

    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles ="Admin")]
    public class AdminController(AdminProductService adminProductService) : ControllerBase
    {
        private AdminProductService _adminProductService { get; } = adminProductService;

        [HttpGet("pendingProducts")]
        
        public async Task<IActionResult> GetPendingProducts()
        {
            var response = await _adminProductService.GetPendingProductsAsync();

            return Ok(response);
        }
        [HttpGet("approvedProducts")]
        public async Task<IActionResult> GetApprovedProducts()
        {
            var response = await _adminProductService.GetApprovedProductAsync();

            return Ok(response);
        }
        [HttpGet("rejectedProducts")]
        public async Task<IActionResult> GetRejectedProducts()
        {
            var response = await _adminProductService.GetRejectedProductAsync();

            return Ok(response);
        }

        [HttpGet("pendingProducts/{productId:guid}/approve")]
        public async Task<IActionResult> ApproveProduct(Guid productId)
        {
            var response = await _adminProductService.ApproveProductAsync(productId);

            return Ok(response);
        }
        [HttpGet("pendingProducts/{productId:guid}/reject")]
        public async Task<IActionResult> RejectProduct(Guid productId)
        {
            var response = await _adminProductService.RejectProductAsync(productId);

            return Ok(response);
        }

    }
}