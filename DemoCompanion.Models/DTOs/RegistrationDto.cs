
using DemoCompanion.Models.Models;
using System.ComponentModel.DataAnnotations;

namespace DemoCompanion.Models.DTOs
{
    public class RegistrationDto
    {
        [Required] public string Name { get; set; } = string.Empty;
        [Required] public string Email { get; set; } = string.Empty;
        [Required] public Role UserRole { get; set; } = Role.sales;
    }
}
