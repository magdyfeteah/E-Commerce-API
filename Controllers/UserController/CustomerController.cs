using System;
using System.Security.Claims;
using ECommerce.Requests;
using ECommerce.Requests.CartRequest;
using ECommerce.Services;
using ECommerce.Services.CartService;
using ECommerce.Services.OrderService;
using ECommerce.Services.PaymentService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomerController(
        CustomerService customerService,
        CartService cartService,
        OrderService orderService,
        PaymentService paymentService) : ControllerBase
    {
        
        private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private readonly CustomerService _customerService = customerService;
        private readonly CartService _cartService = cartService;
        private readonly OrderService _orderService = orderService;
        private readonly PaymentService _paymentService = paymentService;

        [HttpGet]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult> GetAllCustomers()
        {
            var response = await _customerService.GetAllCustomersAsync();
            return Ok(response);
        }
        [Authorize(Roles ="Admin")]
        [HttpGet("{customerId:guid}",Name = nameof(GetCustomerById))]
        public async Task<IActionResult> GetCustomerById(Guid customerId)
        {
            var response = await _customerService.GetCustomerAsync(customerId);
            return Ok(response);

        }
        [Authorize(Roles ="Customer")]
        [HttpGet("me",Name = nameof(GetCustomer))]
        public async Task<IActionResult> GetCustomer()
        {
            var response = await _customerService.GetCustomerAsync(CurrentUserId);
            return Ok(response);

        }

        [Authorize(Roles ="Customer")]
        [HttpDelete("me")]
        public async Task<IActionResult> Delete()
        {
                await _customerService.DeleteCustomerAsync(CurrentUserId);

                return Ok(new{message ="Customer deleted successfully.."});
        }
        [Authorize(Roles ="Customer")]
        [HttpPatch("me")]
        public async Task<IActionResult> Update([FromBody] UpdateCustomerRequest request)
        {
                await _customerService.UpdateCustomerAsync(request,CurrentUserId);

                return Ok(new{message ="Customer updated successfully.."});
        }
        [Authorize(Roles ="Customer")]
        [HttpGet("me/cart/items")]
        public async Task<IActionResult> GetCart()
        {
            var response = await _cartService.GetCartAsync(CurrentUserId);

            return Ok(response);
        }
        [Authorize(Roles ="Customer")]
        [HttpPost("me/cart/items")]
        public async Task<IActionResult> AddToCart( [FromBody] AddToCartRequest request)
        {
            await _cartService.AddToCartAsync(request,CurrentUserId);
            
            return Ok(await _cartService.GetCartAsync(CurrentUserId));
        }
        [Authorize(Roles ="Customer")]
        [HttpGet("me/orders")]
        public async Task<IActionResult> GetAllOrders()
        {
            var response = await _orderService.GetAllOrdersAsync(CurrentUserId);

            return Ok(response);
        }
        [Authorize(Roles ="Customer")]
        [HttpGet("me/orders/{orderId:guid}")]
        public async Task<IActionResult> GetOrderById(Guid orderId)
        {
            var response = await _orderService.GetOrderByIdAsync(CurrentUserId , orderId);

            return Ok(response);
        }
        [Authorize(Roles ="Customer")]
        [HttpPost("me/orders/checkout")]
    public async Task<IActionResult> Checkout()
        {
            var response = await _orderService.CheckoutAsync(CurrentUserId);

            return Ok(response);
        }
        [Authorize(Roles ="Customer")]

        [HttpPost("me/orders/{orderId:guid}/pay")]
    public async Task<IActionResult> CreatePay(Guid orderId)
        {
            var response = await _paymentService.CreatePaymentUrlAsync(CurrentUserId,orderId);

            return Ok(response);
        }
        [Authorize(Roles ="Customer")]
        [HttpPost("me/orders/{orderId:guid}/delivered")]
    public async Task<IActionResult> OrderDelivered( Guid orderId)
        {
            await _orderService.OrderDeliveredAsync(CurrentUserId,orderId);

            return Ok(new {message = "Order has Delivered successfully. "});
        }
        [Authorize(Roles ="Customer")]
        [HttpPost("me/orders/{orderId:guid}/cancelled")]
    public async Task<IActionResult> OrderCancelled( Guid orderId)
        {
            await _orderService.OrderCancelledAsync(CurrentUserId,orderId);

            return Ok(new {message = "Order has cancelled successfully. "});
        }

    }
}