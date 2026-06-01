using System;
using ECommerce.Services.ProductService;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers.ProductController
{
    [ApiController]
    [Route("api/products")]
    public class ProductController(ProductService productService) : ControllerBase
    {
        private ProductService _productService { get; set;} = productService;

        [HttpGet]
        public async Task<IActionResult> GetProducts(
            [FromQuery] string? categoryName,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var response = await _productService.GetProductsAsync(categoryName,pageNumber,pageSize);
            return Ok(response);
        }

        [HttpGet("{productId:guid}")]
        public async Task<IActionResult> GetProductById(Guid productId)
        {
            var response = await _productService.GetProductById(productId);

            return Ok(response);
        }
       

        
    }
}