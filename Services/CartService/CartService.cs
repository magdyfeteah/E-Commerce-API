using ECommerce.Data;
using ECommerce.Models.Carts;
using ECommerce.Requests.CartRequest;
using ECommerce.Responses.CartResponse;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services.CartService
{
    public class CartService(AppDbContext context)
    {
        private AppDbContext _context { get; set;} = context;


        public async Task<CartResponse> GetCartAsync(Guid customerId)
        {
            var cart = await _context.Carts.AsNoTracking()
                                            .Include(c=>c.CartItems)
                                            .ThenInclude(c=>c.Product)
                                            .ThenInclude(p=>p.Seller)
                                            .FirstOrDefaultAsync(c=>c.CustomerId ==customerId)
                                            ?? throw new KeyNotFoundException("Cart not found!");

            return CartResponse.FromModel(cart);
        }
        public async Task AddToCartAsync(AddToCartRequest request ,Guid customerId)
        {
            var product= await _context.Products
                                .FirstOrDefaultAsync(p=>p.Id == request.ProductId && p.Status== Enums.ProductStatus.Approved) 
                                ?? throw new KeyNotFoundException("Product not found!");
            
            if(product.Stock < request.Quantity)
                throw new InvalidOperationException("Insufficient stock!");
            
            var cart = await _context.Carts
                            .Include(c=>c.CartItems)
                            .FirstOrDefaultAsync(c=>c.CustomerId == customerId );
            if (cart == null)
            {
                cart = new Cart
                {
                    Id = Guid.NewGuid(),
                    CustomerId = customerId,
                    CartItems = new List<CartItem>()

                };
                await _context.Carts.AddAsync(cart);
            }

                var cartItem = cart.CartItems.FirstOrDefault(c=>c.ProductId == product.Id);

                if (cartItem != null){
                    if(product.Stock < cartItem.Quantity + request.Quantity)
                        throw new InvalidOperationException("Insufficient stock!");
                    cartItem.Quantity += request.Quantity;
                }
                else
                {
                    cart.CartItems.Add(new CartItem
                    {
                        Id = Guid.NewGuid(),
                        CartId = cart.Id,
                        ProductId = request.ProductId,
                        Quantity= request.Quantity
                    });
                }
                await _context.SaveChangesAsync();
            }

        public async Task RemoveItemAsync(Guid customerId,Guid productId)
        {
            var cartItem = await _context.CartItems.Include(c=>c.Cart)
                                    .FirstOrDefaultAsync(c=>c.ProductId ==productId && c.Cart.CustomerId == customerId)
                                    ?? throw new KeyNotFoundException("Item not Found!");
            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateItemAsync(Guid customerId,Guid productId , UpdateCartRequest request)
        {
            var cartItem = await _context.CartItems
                                    .Include(c=>c.Cart)
                                    .Include(c=>c.Product)
                                    .FirstOrDefaultAsync(c=>c.ProductId ==productId && c.Cart.CustomerId == customerId)
                                    ?? throw new KeyNotFoundException("Item not Found!");
            if (cartItem.Product.Stock < request.Quantity)
                    throw new InvalidOperationException("Insufficient stock!");
            cartItem.Quantity = request.Quantity;
            await _context.SaveChangesAsync();
        }



        }
    }
