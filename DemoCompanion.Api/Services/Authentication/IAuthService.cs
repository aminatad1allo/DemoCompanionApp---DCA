using DemoCompanion.Models.DTOs;

namespace DemoCompanion.Api.Services.Authentication
{
    public interface IAuthService
    {
        Task<ResponseDto<TokenDto>> AuthenticateAsync(LoginDto loginDto);
        Task<ResponseDto<UserDetailsDto>> RegisterAsync(RegistrationDto registrationDto);
    }
}