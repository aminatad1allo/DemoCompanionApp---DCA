namespace DemoCompanion.Api.Entities
{
    public class IntergrationToken
    {
        public int Id { get; set; }
        public int OrganisationId { get; set; }
        public string UserName { get; set; }
        //public string ClientId { get; set; } = "ExternalClient";
        //public string Provider { get; set; } = "WebHostService"; 
        public string? AccessToken { get; set; } //Bearer
        public string? RefreshToken { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public int? ExpiresIn { get; set; }
        public string? Scope { get; set; }
        public string? Status { get; set; }
    }
}
