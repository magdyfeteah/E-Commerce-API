using ECommerce.Requests.CartRequest;

namespace ECommerce.Validation.CartValidator
{
    public partial class CartValidator<T> where T : CartBaseRequest
    {
        public class AddToCartValidator
        : CartValidator<AddToCartRequest>
    {
        public AddToCartValidator()
        {
            AddCommonRules();
        }
    }
    }
}