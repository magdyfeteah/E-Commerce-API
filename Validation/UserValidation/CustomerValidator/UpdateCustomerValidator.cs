using ECommerce.Requests;

namespace ECommerce.Validation
{
    public class UpdateCustomerValidator : CustomerBaseValidator<UpdateCustomerRequest>
    {
        public UpdateCustomerValidator()
        {
            AddCommonRules();
        }
    }
}