using ECommerce.Data;
using ECommerce.Models.User;
using ECommerce.Requests;

namespace ECommerce.Extensions
{
    public static partial class CustomerExtensions
    {
    
        public static void UpdateForm(this Customer customer ,UpdateCustomerRequest request )
        {
        
            if (!String.IsNullOrWhiteSpace(request.FullName))
                customer.FullName = request.FullName;

            if (!String.IsNullOrWhiteSpace(request.Email))
                customer.Email = request.Email;

            if (!String.IsNullOrWhiteSpace(request.Password))
                customer.Password = request.Password;

            if (!String.IsNullOrWhiteSpace(request.Address))
                customer.Address = request.Address;

            if (!String.IsNullOrWhiteSpace(request.City))
                customer.City = request.City;

            if (!String.IsNullOrWhiteSpace(request.Phone))
                customer.Phone = request.Phone;


            
        }
}
}