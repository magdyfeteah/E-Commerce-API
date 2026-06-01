using ECommerce.Models.Carts;

namespace ECommerce.Responses.CartResponse
{
    public class CartItemResponse
    {
        public Guid Id { get; set; }
        public int Quantity { get; set; }
        public ProductResponse.ProductResponse Product { get; set; }


        public static CartItemResponse FromModel(CartItem item)
        {
            var cartItemResponse = new CartItemResponse
            {
                Id = item.Id,
                Quantity = item.Quantity ,
                Product = ProductResponse.ProductResponse.FromModel(item.Product)
            };

            return cartItemResponse;
        }

        public static List<CartItemResponse> FromModels(List<CartItem> items)
        {
            return items.Select(FromModel).ToList();
        }
    }
}