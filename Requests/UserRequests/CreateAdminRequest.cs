namespace ECommerce.Requests
{
    public class CreateAdminRequest
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }     
    }
}