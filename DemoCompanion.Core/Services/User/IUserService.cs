
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.App.Services.User
{
    /// <summary>
    /// Provides user-related operations such as password management.
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Updates the current user's password.
        /// </summary>
        /// <param name="changePasswordDto">Contains the current and new password.</param>
        /// <returns>A response indicating success or failure, with a message.</returns>
        Task<ResponseDto<string>> UpdatePasswordAsync(ChangePasswordDto changePasswordDto);
    }
}
