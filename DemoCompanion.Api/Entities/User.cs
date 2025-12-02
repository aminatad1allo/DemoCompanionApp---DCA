using DemoCompanion.Models.Models;

namespace DemoCompanion.Api.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? PasswordHash { get; set; }
        public Role UserRole { get; set; }
        public int OrganisationId { get; set; }
    }

}
