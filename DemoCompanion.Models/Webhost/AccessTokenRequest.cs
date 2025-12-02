

namespace DemoCompanion.Models.Webhost
{
    public class AccessTokenRequest
    {
        public string GrantType { get; set; } = "password";
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ClientId { get; set; } = "ExternalClient";
    }
}
