using DemoCompanion.Api.Repositories.User;
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.Api.Services.User
{
    public class UserService : IUserService
    {
        private readonly IDatabaseUserRepository _databaseUserRepository;

        public UserService(IDatabaseUserRepository databaseUserRepository)
        {
            _databaseUserRepository = databaseUserRepository;
        }

        public async Task<ResponseDto<string>> UpdatePasswordAsync(int userId, ChangePasswordDto changePasswordDto)
        {
            var user = await _databaseUserRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return new ResponseDto<string>
                {
                    Success = false,
                    Message = "Gebruiker niet gevonden.",
                    Data = null
                };
            }

            if (!BCrypt.Net.BCrypt.Verify(changePasswordDto.CurrentPassword, user.PasswordHash))
            {
                return new ResponseDto<string>
                {
                    Success = false,
                    Message = "Huidig wachtwoord is onjuist.",
                    Data = null
                };
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);
            await _databaseUserRepository.Update(user);

            return new ResponseDto<string>
            {
                Success = true,
                Message = "Wachtwoord succesvol bijgewerkt.",
                Data = null
            };
        }

    }
}