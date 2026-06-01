using ECommerce.Requests;
using FluentValidation;

namespace ECommerce.Validation.UserValidation
{
    public class CreateSellerValidator : SellerBaseValidator<CreateSellerRequest>
    {
        public CreateSellerValidator()
        {
            

            RuleFor(x=>x.FullName)
            .NotEmpty().WithMessage("Full name is required.");

            RuleFor(x=>x.Email)
            .NotEmpty().WithMessage("Email is required");

            RuleFor(x=>x.Password)
            .NotEmpty().WithMessage("Password is required");

            RuleFor(x=>x.StoreName)
            .NotEmpty().WithMessage("Store Name is required");

            RuleFor(x=>x.StoreDescription)
            .NotEmpty().WithMessage("Store description is required");
            
            RuleFor(x=>x.StoreAddress)
            .NotEmpty().WithMessage("Store address is required");

            AddCommonRules();
        }
    }
}