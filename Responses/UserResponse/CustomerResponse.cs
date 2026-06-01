using ECommerce.Models.User;

namespace ECommerce.Responses
{
    public class CustomerResponse
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        
        public static CustomerResponse FromModel( Customer customer)
        {
            var customerResponse = new CustomerResponse
            {
                Id = customer.Id,
                FullName = customer.FullName,
                Email = customer.Email,
                Address = customer.Address,
                City = customer.City,
                Phone = customer.Phone
                
            };


            return customerResponse;
        }

        public static List<CustomerResponse> FromModels( List<Customer> customers)
        {
            return customers.Select(FromModel).ToList();
        }
    }


}