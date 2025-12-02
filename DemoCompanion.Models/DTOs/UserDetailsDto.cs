
using DemoCompanion.Models.Models;

namespace DemoCompanion.Models.DTOs
{
    public class UserDetailsDto
    {
        public int UserId { get; set; }
        public string? Email { get; set; }
        public string? Name { get; set; }
        public Role UserRole { get; set; }
    }
}
