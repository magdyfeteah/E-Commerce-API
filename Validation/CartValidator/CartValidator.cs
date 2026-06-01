using ECommerce.Requests.CartRequest;
using FluentValidation;

namespace ECommerce.Validation.CartValidator
{
    public partial class CartValidator<T> : AbstractValidator<T>
    where T : CartBaseRequest
    {
        protected void AddCommonRules()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty()
                .WithMessage("Product id is required.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be greater than 0.");
        }
    }
}