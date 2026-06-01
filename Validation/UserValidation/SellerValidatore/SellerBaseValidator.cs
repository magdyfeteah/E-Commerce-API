using ECommerce.Requests;
using FluentValidation;

namespace ECommerce.Validation.UserValidation
{
    public abstract class SellerBaseValidator<T> : UserBaseValidator<T>
        where T : SellerBaseRequest
    {
        public void AddCommonRules()
        {
            AddUserRules();

            RuleFor(x=>x.StoreName)
            .Cascade(CascadeMode.Stop)
            .Length(3,255).WithMessage("Store name must be between 3 and 255 characters.")
            .When(x=>x.StoreName != null);

            RuleFor(x=>x.StoreDescription)
            .Cascade(CascadeMode.Stop)
            .Length(3,255).WithMessage("Store description must be between 3 and 255 characters.")
            .When(x=>x.StoreDescription != null);

            RuleFor(x=>x.StoreAddress)
            .Cascade(CascadeMode.Stop)
            .Length(3,255).WithMessage("Store address  must be between 3 and 255 characters.")
            .When(x=>x.StoreAddress != null);
        }
    }
}