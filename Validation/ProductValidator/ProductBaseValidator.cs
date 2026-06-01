using System.Xml.Linq;
using ECommerce.Requests.ProductRequest;
using FluentValidation;

namespace ECommerce.Validation.ProductValidator
{
    public abstract class ProductBaseValidator<T> : AbstractValidator<T>
    where T : ProductBaseRequest
    {
        protected void AddCommonRules()
        {
            RuleFor(x=>x.Name)
            .Cascade(CascadeMode.Stop)
            .Length(3,255).WithMessage("Product name must be between 3 and 255 character.")
            .When(x=> x.Name != null);

            RuleFor(x=>x.Description)
            .Cascade(CascadeMode.Stop)
            .Length(3,255).WithMessage("Product Description must be between 3 and 255 character.")
            .When(x=>x.Description != null);

            RuleFor(x=>x.UnitPrice)
            .Cascade(CascadeMode.Stop)
            .PrecisionScale(18,2,true)
            .GreaterThan(0).WithMessage("Product price must be more than 0$")
            .When(x=> x.UnitPrice != null);

            RuleFor(x=>x.DiscountPercentage)
            .Cascade(CascadeMode.Stop)
            .InclusiveBetween(0,100).WithMessage("Product discount percentage must be between 0 and 100")
            .When(x=> x.DiscountPercentage != null);

            RuleFor(x=>x.Stock)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(0).WithMessage("Product stock must be more than or equal to 0")
            .When(x=> x.Stock != null);

            RuleFor(x=>x.CategoryName)
            .Cascade(CascadeMode.Stop)
            .Length(3,255).WithMessage("Product category name must be between 3 and 255 character.")
            .When(x=>x.CategoryName != null);
        }
    }
}