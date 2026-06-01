using ECommerce.Requests.UserRequests;
using FluentValidation;

namespace ECommerce.Validation.UserValidation
{
    public abstract class UserBaseValidator<T>: AbstractValidator<T>
    where T : UserBaseRequest
    {
        protected void AddUserRules()
        {
            RuleFor(x=>x.FullName)
            .Cascade(CascadeMode.Stop)
            .Length(3,255).WithMessage("Full name must be between 3 and 255 characters long.")
            .Matches(@"^[a-zA-Z\s]+$").WithMessage("Full name can only contain letters and spaces.")
            .Must(name=> name ==null ||name ==name.Trim()).WithMessage("Full name must not start or end with spaces.")
            .When(x => x.FullName != null);

            RuleFor(x=>x.Email)
            .Cascade(CascadeMode.Stop)
            .Length(8,255).WithMessage("Email must be between 8 and 255 characters")
            .EmailAddress().WithMessage("please enter a valid email address (e.g, user@example.com).")
            .When(x => x.Email != null);;

            RuleFor(x=>x.Password)
            .Cascade(CascadeMode.Stop)
            .Length(8,18).WithMessage("Password must be between 8 and 18 character")
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase character.")
            .Matches(@"[a-z]").WithMessage("Password must contain at least one lower character.")
            .Matches(@"[\d]").WithMessage("Password must contain at least one number.")
            .Matches(@"[\W]").WithMessage("Password must contain at least one special character")
            .When(x => x.Password != null);;
        }
    }
}