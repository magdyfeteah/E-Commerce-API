using ECommerce.Requests.UserRequests;

namespace ECommerce.Requests
{
    public class CustomerBaseRequest : UserBaseRequest
    {
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Phone { get; set; }
    }

    public class CreateCustomerRequest : CustomerBaseRequest
    {

    }
    public class UpdateCustomerRequest : CustomerBaseRequest
    {
    }
}