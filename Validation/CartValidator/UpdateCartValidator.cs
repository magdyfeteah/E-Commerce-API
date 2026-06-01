using ECommerce.Requests.CartRequest;
using FluentValidation;

namespace ECommerce.Validation.CartValidator
{
    public partial class CartValidator<T> where T : CartBaseRequest
    {
        public class UpdateCartValidator
        : AbstractValidator<UpdateCartRequest>
    {
        public UpdateCartValidator()
        {
            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than 0.");
        }
    }
    }
}