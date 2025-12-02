using DemoCompanion.Models.DTOs;

namespace DemoCompanion.Api.Services.User
{
    public interface IUserService
    {
        Task<ResponseDto<string>> UpdatePasswordAsync(int userId, ChangePasswordDto changePasswordDto);

    }
}