namespace ECommerce.Requests.CartRequest
{

    public class CartBaseRequest
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
    public class AddToCartRequest : CartBaseRequest
    {
        
    }
    public class UpdateCartRequest 
    {
        public int Quantity { get; set; }
        
    }
}