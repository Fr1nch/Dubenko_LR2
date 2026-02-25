namespace Dubenko_LR2.Services
{
    public class AuthSettings
    {
        public string SecretKey { get; set; } = "SuperSecretKeyForJWT123456789012"; // минимум 32 символа
        public string Issuer { get; set; } = "DubenkoLR2Issuer";
        public string Audience { get; set; } = "DubenkoLR2Audience";
        public int LifetimeMinutes { get; set; } = 1440;
    }
}
