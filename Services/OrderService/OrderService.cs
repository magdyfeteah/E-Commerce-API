using ECommerce.Data;
using ECommerce.Models.Orders;
using ECommerce.Responses.OrderResponse;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services.OrderService
{
    public class OrderService(AppDbContext context)
    {
        private AppDbContext _context { get; set;} = context;

        public async Task<List<OrderResponse>> GetAllOrdersAsync(Guid customerId)
        {
            var orders = await _context.Orders
                                        .Include(o => o.OrderItems).ThenInclude(o=>o.Product)
                                        .Where(o => o.CustomerId == customerId)
                                        .OrderByDescending(o => o.CreatedAt)
                                        .ToListAsync();

            return OrderResponse.FromModels(orders);
        }
        public async Task<OrderResponse> CheckoutAsync(Guid customerId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            
            try
            {
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = customerId,
                CreatedAt = DateTime.UtcNow,
                Status = Enums.OrderStatus.Pending,
                OrderItems = new List<OrderItem>()
            };
            var cart = await _context.Carts.Include(c=>c.CartItems).ThenInclude(ca=>ca.Product)
                            .FirstOrDefaultAsync(c=>c.CustomerId == customerId)
                                ?? throw new KeyNotFoundException("Cart not found!");
            if (!cart.CartItems.Any())
                throw new InvalidOperationException("Cart is empty!");
                
        

            foreach (var item in cart.CartItems)
            {
                var product = item.Product;
                var finalPrice = product.UnitPrice -(product.DiscountPercentage * product.UnitPrice /100);
                order.OrderItems.Add(new OrderItem
                {
                    Id = Guid.NewGuid(),
                    Product = product,
                    Quantity = item.Quantity,
                    UnitPrice = product.UnitPrice,
                    DiscountPercentage = product.DiscountPercentage,
                    FinalPrice = finalPrice
                });
                order.TotalAmount += finalPrice * item.Quantity;

                if (product.Stock < item.Quantity)
                    throw new InvalidOperationException($"{product.Name} has  insufficient stock!");

                product.Stock -= item.Quantity;
            }
                await _context.Orders.AddAsync(order);
                _context.CartItems.RemoveRange(cart.CartItems);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return OrderResponse.FromModel(order);
            }
            catch 
            {
                await transaction.RollbackAsync();
                throw;
            }
        
        }
    
    public async Task<OrderResponse> GetOrderByIdAsync(Guid customerId ,Guid orderId)
        {
            var order = await _context.Orders
                                    .Include(o=>o.OrderItems)
                                    .ThenInclude(o=>o.Product)
                                    .FirstOrDefaultAsync(
                                    o=>o.CustomerId == customerId && 
                                    o.Id==orderId)
                                    ?? throw new KeyNotFoundException($"Order with this Id: {orderId} is not found!");
            return OrderResponse.FromModel(order);
        }

    public async Task OrderShippedAsync(Guid sellerId , Guid orderId)
        {
            var order = await _context.Orders.Include(o=>o.OrderItems).ThenInclude(oi=>oi.Product)
                                            .FirstOrDefaultAsync(
                                                o=>o.Id == orderId )
                                                ??throw new KeyNotFoundException($"Order with this Id: {orderId} is not found!");
            var sellerHasProducts = order.OrderItems
            .Any(oi => oi.Product.SellerId == sellerId);

    if (!sellerHasProducts)
        throw new UnauthorizedAccessException(
            "You are not allowed to ship this order!");
    
    if (order.Status == Enums.OrderStatus.Delivered)
        throw new InvalidOperationException( "Delivered order cannot be shipped!");
        
    if (order.Status == Enums.OrderStatus.Shipped)
        throw new InvalidOperationException(  "Order is already shipped!");

    if (order.Status != Enums.OrderStatus.Paid)
        throw new InvalidOperationException(   "Only paid orders can be shipped!");

    
            order.Status = Enums.OrderStatus.Shipped;
            await _context.SaveChangesAsync();
                                            
        }
    public async Task OrderDeliveredAsync(Guid customerId , Guid orderId)
        {
            var order = await _context.Orders.Include(o=>o.OrderItems)
                                            .FirstOrDefaultAsync(
                                                o=>o.Id == orderId &&
                                                o.CustomerId == customerId)
                                                ??throw new KeyNotFoundException($"Order with this Id: {orderId} is not found!");
            

            if (order.Status == Enums.OrderStatus.Delivered)
                throw new InvalidOperationException("Order is already delivered!");

            if (order.Status == Enums.OrderStatus.Cancelled)
                throw new InvalidOperationException("Cancelled order cannot be delivered!");

            if (order.Status != Enums.OrderStatus.Shipped)
                throw new InvalidOperationException("Only shipped order can be delivered!");
            order.Status = Enums.OrderStatus.Delivered;
            await _context.SaveChangesAsync();
                                            
        }
    public async Task OrderCancelledAsync(Guid customerId , Guid orderId)
        {
            var order = await _context.Orders.Include(o=>o.OrderItems)
                                            .ThenInclude(oi=>oi.Product)
                                            .FirstOrDefaultAsync(
                                                o=>o.Id == orderId &&
                                                o.CustomerId == customerId)
                                                ??throw new KeyNotFoundException($"Order with this Id: {orderId} is not found!");
                if (order.Status == Enums.OrderStatus.Delivered)
                    throw new InvalidOperationException(
                        "Delivered order cannot be cancelled!");

                if (order.Status == Enums.OrderStatus.Shipped)
                    throw new InvalidOperationException(
                        "Shipped order cannot be cancelled!");

                if (order.Status == Enums.OrderStatus.Cancelled)
                    throw new InvalidOperationException(
                        "Order is already cancelled!");

            order.Status = Enums.OrderStatus.Cancelled;
            foreach (var item in order.OrderItems)
            {
                var product = item.Product;
                product.Stock += item.Quantity;
            }
            await _context.SaveChangesAsync();
                                            
        }
        
    }
}