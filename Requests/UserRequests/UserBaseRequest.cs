namespace ECommerce.Requests.UserRequests
{
    public class UserBaseRequest
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}