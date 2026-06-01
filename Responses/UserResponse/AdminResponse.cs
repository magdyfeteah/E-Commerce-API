using ECommerce.Models.User;

namespace ECommerce.Responses
{
    public class AdminResponse
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }


        public static AdminResponse FromModel(User user)
        {
            var adminResponse = new AdminResponse
            {
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };


            return adminResponse;
        }
    }


}