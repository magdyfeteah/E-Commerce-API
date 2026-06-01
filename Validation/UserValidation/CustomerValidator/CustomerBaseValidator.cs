using ECommerce.Requests;
using ECommerce.Validation.UserValidation;
using FluentValidation;

namespace ECommerce.Validation
{
    public abstract class CustomerBaseValidator<T> : UserBaseValidator<T>
    where T : CustomerBaseRequest 
    {
        protected void AddCommonRules()
        {
           
            AddUserRules();
            
            RuleFor(x=>x.Address)
            .Cascade(CascadeMode.Stop)
            .Length(3,255).WithMessage("Address must be between 3 and 255 characters.")
            .Matches(@"^[A-Za-z\s\d]+$").WithMessage("Address can only contain letters, numbers, and spaces.")
            .When(x => x.Address != null);

            RuleFor(x=>x.City)
            .Cascade(CascadeMode.Stop)
            .Length(3,50).WithMessage("City must be between 3 and 50 characters.")
            .Matches(@"^[A-Za-z\s]+$").WithMessage("City can only contain letters, numbers, and spaces.")
            .When(x => x.City != null);

            RuleFor(x=>x.Phone)
            .Cascade(CascadeMode.Stop)
            .Matches(@"^\d{11}$").WithMessage("Phone number must be exactly 11 digits and contain only numbers.")
            .When(x => x.Phone != null);
        }
        }
    }
