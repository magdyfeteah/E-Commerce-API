using ECommerce.Requests.ProductRequest;
using FluentValidation;

namespace ECommerce.Validation.ProductValidator
{
    public class CreateProductValidator : ProductBaseValidator<CreateProductRequest>
    {
        public CreateProductValidator()
        {

            RuleFor(x=>x.Name)
            .NotEmpty().WithMessage("Product name is required.");

            RuleFor(x=>x.Description)
            .NotEmpty().WithMessage("Product description is required.");

            RuleFor(x=>x.UnitPrice)
            .NotEmpty().WithMessage("Product price is required.");

            RuleFor(x=>x.DiscountPercentage)
            .NotEmpty().WithMessage("Product discount percentage is required.");

            RuleFor(x=>x.Stock)
            .NotEmpty().WithMessage("Product stock is required.");

            RuleFor(x=>x.CategoryName)
            .NotEmpty().WithMessage("Product category name is required.");

            AddCommonRules();
        }
    }
}