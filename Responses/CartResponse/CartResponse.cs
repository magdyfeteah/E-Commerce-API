using ECommerce.Models.Carts;

namespace ECommerce.Responses.CartResponse
{
    public class CartResponse
    {
        public Guid Id { get; set; }
        public ICollection<CartItemResponse> CartItems { get; set; }


        public static CartResponse FromModel(Cart cart)
        {
            var cartResponse  = new CartResponse
            {
                Id = cart.Id,
                CartItems = CartItemResponse.FromModels(cart.CartItems.ToList())
            };
            return cartResponse;
        }
    }
}