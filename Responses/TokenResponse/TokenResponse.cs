namespace ECommerce.Responses.TokenResponse
{
    public class TokenResponse
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime TimeExpires { get; set; }
    }
}