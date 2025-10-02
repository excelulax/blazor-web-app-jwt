namespace BlazorApp1.Models
{
    public class TokenClaims
    {
        public string Sub { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Jti { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string OrmuzdClientId { get; set; } = string.Empty;
        public long Exp { get; set; }
        public string Iss { get; set; } = string.Empty;
        public string Aud { get; set; } = string.Empty;
    }
}
