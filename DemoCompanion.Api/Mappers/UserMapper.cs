using DemoCompanion.Api.Entities;
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.Api.Mappers
{
    public static class UserMapper
    {
        public static UserDetailsDto ToUserDetailsDto(this User user) => new UserDetailsDto
        {
            UserId = user.UserId,
            Email = user.Email,
            Name = user.Name,
            UserRole = user.UserRole,

        };
    }
}