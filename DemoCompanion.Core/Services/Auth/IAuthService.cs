
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.App.Services.Auth
{
    /// <summary>
    /// Defines authentication operations such as login and user registration.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Attempts to log in a user with the provided credentials.
        /// </summary>
        /// <param name="loginDto">Login data including email and password.</param>
        /// <returns>A response containing a JWT token if successful.</returns>
        Task<ResponseDto<TokenDto>> LoginAsync(LoginDto loginDto);

        /// <summary>
        /// Registers a new user with the given details.
        /// </summary>
        /// <param name="registrationDto">User registration data.</param>
        /// <returns>A response containing user details upon successful registration.</returns>
        Task<ResponseDto<UserDetailsDto>> RegisterAsync(RegistrationDto registrationDto);
    }
}
