using ECommerce.Requests;
using FluentValidation;

namespace ECommerce.Validation
{
    public class CreateCustomerValidator : CustomerBaseValidator<CreateCustomerRequest>
    {
        public CreateCustomerValidator()
        {
            
            RuleFor(x=>x.FullName)
            .NotEmpty().WithMessage("Full name is required.");

            RuleFor(x=>x.Email)
            .NotEmpty().WithMessage("Email is required");

            RuleFor(x=>x.Password)
            .NotEmpty().WithMessage("Password is required");

            RuleFor(x=>x.Address)
            .NotEmpty().WithMessage("Address is required");

            RuleFor(x=>x.City)
            .NotEmpty().WithMessage("City is required");

            RuleFor(x=>x.Phone)
            .NotEmpty().WithMessage("Phone is required");

            AddCommonRules();
        }
    }
}