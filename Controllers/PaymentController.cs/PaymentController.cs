using System.Text.Json;
using ECommerce.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/payments")] 
        public class PaymobWebhookController(AppDbContext context) : ControllerBase
    {
        private readonly AppDbContext _context = context;

        [HttpPost("webhook")]
public async Task<IActionResult> HandleWebhook([FromBody] JsonElement response)
{
    try
    {
        Console.WriteLine(response.ToString());
            var type = response
                    .GetProperty("type")
                    .GetString();

                if (type != "TRANSACTION")
                {
                    Console.WriteLine(
                        $"Invalid webhook type: {type}");

                    return BadRequest(
                        "Invalid webhook type");
                }


        var obj = response.GetProperty("obj");

        var success = obj
            .GetProperty("success")
            .GetBoolean();

            var transaction = obj
            .GetProperty("id")
            .GetInt64();

        var merchantOrderId = obj
            .GetProperty("order")
            .GetProperty("merchant_order_id")
            .GetString();

        if (string.IsNullOrEmpty(merchantOrderId))
            return BadRequest();

        var pureOrderId = merchantOrderId.Split('_')[0];

        var orderId = Guid.Parse(pureOrderId);

        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order is null)
            return NotFound();

        if (success &&
            order.Status != Enums.OrderStatus.Paid)
        {
            order.Status = Enums.OrderStatus.Paid;

            order.TransactionId = transaction;
            await _context.SaveChangesAsync();
        }

        return Ok();
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);

        return BadRequest();
    }
}
    }
};
