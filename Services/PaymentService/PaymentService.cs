using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ECommerce.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Services.PaymentService
{
    public class PaymentService(
        AppDbContext context,
        HttpClient client,
        IConfiguration configuration)
    {
        private readonly AppDbContext _context = context;
        private readonly HttpClient _httpClient = client;
        private readonly IConfiguration _configuration = configuration;

        public async Task<string> CreatePaymentUrlAsync(Guid customerId, Guid orderId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CustomerId == customerId)
                ?? throw new KeyNotFoundException("Order not found!");
            
            var customer = await _context.Customers.FirstOrDefaultAsync(c=>c.Id == customerId)
                ??  throw new KeyNotFoundException("Customer not found!");

            var secretKey = _configuration["Paymob:ApiKey"]; 
            var publicKey = _configuration["Paymob:PublicKey"];
            var integrationId = int.Parse(_configuration["Paymob:IntegrationId"]!);

            var names = customer.FullName.Split(" ");

            var requestBody = new
            {
                amount = (int)(order.TotalAmount * 100), 
                currency = "EGP",
                payment_methods = new[] { integrationId },
                items = new object[] { }, 
                billing_data = new
                {
                    apartment = "NA",
                    floor = "NA",
                    first_name = names.First(),
                    last_name = names.Length > 1
                        ? string.Join(" ", names.Skip(1))
                        : "NA",
                    street = customer.Address ?? "NA",
                    building = "NA",
                    phone_number = customer.Phone,
                    city = customer.City,
                    country = "EGY",
                    email = customer.Email,
                    postal_code = "NA",
                    state = "NA"
                },
                // في جسم الـ requestBody، هنخلي الـ reference فريد في كل محاولة دفع لنفس الأوردر
        special_reference = $"{order.Id}_{Guid.NewGuid().ToString()[..8]}"
            };

            // تصفية الهيدرز وإرسال الـ Secret-Key الجديد
            _httpClient.DefaultRequestHeaders.Remove("Authorization");
            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"Secret-Key {secretKey}");

            var response = await _httpClient.PostAsJsonAsync(
                "https://accept.paymob.com/v1/intention/",
                requestBody);

            var responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[Paymob New API Response]: {responseBody}");

            response.EnsureSuccessStatusCode();

            var result = JsonSerializer.Deserialize<JsonElement>(responseBody);
            var clientSecret = result.GetProperty("client_secret").GetString();

            // بناء رابط الـ Unified Checkout الجديد
            var paymentUrl = $"https://accept.paymob.com/unifiedcheckout/?publicKey={publicKey}&clientSecret={clientSecret}";

            return paymentUrl;
        }
    }
}