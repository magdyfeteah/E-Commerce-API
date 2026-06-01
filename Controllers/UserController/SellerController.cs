using System;
using System.Security.Claims;
using ECommerce.Requests;
using ECommerce.Requests.ProductRequest;
using ECommerce.Services;
using ECommerce.Services.OrderService;
using ECommerce.Services.ProductService;
using ECommerce.Validation.ProductValidator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{

    [ApiController]
    [Route("api/sellers")]
    public class SellerController(SellerService sellerService , SellerProductService sellerProductService , OrderService orderService) : ControllerBase
    {
        private  OrderService _orderService{get;set;} = orderService;
        private Guid CurrentSellerId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private SellerService _sellerService { get;set; } = sellerService;
        private SellerProductService _sellerProductService { get;set; } = sellerProductService;

        [Authorize(Roles ="Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var response = await _sellerService.GetAllSellersAsync();

            return Ok(response);
        }
        [Authorize(Roles ="Admin")]
        [HttpGet("{sellerId:guid}", Name = nameof(GetById))]
        public async Task<IActionResult> GetById(Guid sellerId)
        {
            var response = await _sellerService.GetSellerByIdAsync(sellerId);

            return Ok(response);
        }
        [Authorize(Roles ="Seller")]
        [HttpGet("me", Name = nameof(GetSeller))]
        public async Task<IActionResult> GetSeller()
        {
            var response = await _sellerService.GetSellerByIdAsync(CurrentSellerId);

            return Ok(response);
        }
        [Authorize(Roles ="Seller")]
        [HttpPatch("me")]
        public async Task<IActionResult> Patch([FromBody] UpdateSellerRequest request)
        {
            await _sellerService.UpdateAsync(request,CurrentSellerId);

            return Ok(new{message= "Seller updated successfully."});
        }
        [Authorize(Roles ="Seller")]
        [HttpDelete("me")]
        public async Task<IActionResult> Delete()
        {
            await _sellerService.DeleteAsync(CurrentSellerId);

            return Ok("Seller deleted successfully.");
        }
        [Authorize(Roles ="Seller")]
        [HttpGet("me/products")]
        public async Task<IActionResult> GetAllProduct()
        {
            var response = await _sellerProductService.GetAllProductAsync(CurrentSellerId);

            return Ok(response);
        }
        [Authorize(Roles ="Seller")]
        [HttpGet("me/products/{productId:guid}" , Name = nameof(GetProductById))]
        public async Task<IActionResult> GetProductById( Guid productId)
        {
            var response = await _sellerProductService.GetProductById(productId,CurrentSellerId);

            return Ok(response);
        }
        [Authorize(Roles ="Seller")]
        [HttpPost("me/products")]
        public async Task<IActionResult> CreateProduct( [FromBody] CreateProductRequest request)
        {
            var response = await _sellerProductService.CreateProductAsync(request,CurrentSellerId);

            return CreatedAtRoute(nameof(GetProductById),new{CurrentSellerId,productId = response.Id}, response);
        }
        [Authorize(Roles ="Seller")]
        [HttpPatch("me/orders/{orderId:guid}/shipped")]
        public async Task<IActionResult> OrderShipped( Guid orderId)
        {
                await _orderService.OrderShippedAsync(CurrentSellerId,orderId);

            return Ok(new{message= "Order has Shipped Successfully."});
        }

    }
}