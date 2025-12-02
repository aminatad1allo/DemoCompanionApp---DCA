

namespace DemoCompanion.Models.Webhost
{
    public class RefreshTokenRequest
    {
        public string GrantType { get; set; } = "refresh_token";
        public string RefreshToken { get; set; }
        public string ClientId { get; set; } = "ExternalClient";
    }
}
