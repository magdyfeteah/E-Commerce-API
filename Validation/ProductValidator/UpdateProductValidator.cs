using ECommerce.Requests.ProductRequest;

namespace ECommerce.Validation.ProductValidator
{
    public class UpdateProductValidator : ProductBaseValidator<UpdateProductRequest>
    {
        public UpdateProductValidator()
        {
            AddCommonRules();
        }
    }
}