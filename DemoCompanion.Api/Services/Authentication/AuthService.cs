using DemoCompanion.Api.Mappers;
using DemoCompanion.Api.Repositories.User;
using DemoCompanion.Api.Services.Email;
using DemoCompanion.Models.DTOs;
using DemoCompanion.Models.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DemoCompanion.Api.Services.Authentication
{
    public class AuthService : IAuthService
    {
        private readonly IDatabaseUserRepository _databaseUserRepository;
        private readonly JwtSettings _jwtSettings;
        private readonly IEmailService _emailService;

        public AuthService(IDatabaseUserRepository databaseUserRepository, JwtSettings jwtSettings, IEmailService emailService)
        {
            _databaseUserRepository = databaseUserRepository;
            _jwtSettings = jwtSettings;
            _emailService = emailService;
        }

        public async Task<ResponseDto<TokenDto>> AuthenticateAsync(LoginDto loginDto)
        {
            try
            {
                var user = await _databaseUserRepository.GetByEmailAsync(loginDto.Email);

                if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
                {
                    return new ResponseDto<TokenDto>
                    {
                        Success = false,
                        Message = "Ongeldige gebruikersnaam of wachtwoord.",
                        Data = null
                    };
                }
                bool passwordCorrect;

                try
                {
                    passwordCorrect = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);
                }

                catch
                {
                    return new ResponseDto<TokenDto>
                    {
                        Success = false,
                        Message = "Ongeldige hash in database.",
                        Data = null
                    };
                }

                if (!passwordCorrect)
                {
                    return new ResponseDto<TokenDto>
                    {
                        Success = false,
                        Message = "Ongeldige gebruikersnaam of wachtwoord.",
                        Data = null
                    };
                }

                var token = GenerateJwtToken(user);

                return new ResponseDto<TokenDto>
                {
                    Success = true,
                    Message = "Inloggen geslaagd.",
                    Data = new TokenDto
                    {
                        UserToken = token,
                    }
                };
            }
            catch
            {
                return new ResponseDto<TokenDto>
                {
                    Success = false,
                    Message = "Interne fout tijdens inloggen.",
                    Data = null
                };
            }
        }

        public async Task<ResponseDto<UserDetailsDto>> RegisterAsync(RegistrationDto registrationDto)
        {
            try
            {
                if (await _databaseUserRepository.CheckIfEmailExistsAsync(registrationDto.Email))
                {
                    return new ResponseDto<UserDetailsDto>
                    {
                        Success = false,
                        Message = "Het emailadres is al in gebruik",
                        Data = null
                    };
                }
                var temporaryPassword = GenerateRandomPassword(12);

                var user = new Entities.User
                {
                    Email = registrationDto.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(temporaryPassword),
                    OrganisationId = 1,
                    Name = registrationDto.Name,
                    UserRole = registrationDto.UserRole

                };

                await _databaseUserRepository.Add(user);


                var loginLink = $"https://localhost:3000/login?email={Uri.EscapeDataString(user.Email)}";
                await _emailService.SendAsync(user.Email, "Welkom bij DemoCompanion", $@"
            <p>Welkom {user.Name},</p>
            <p>Je account is aangemaakt.</p>
            <p>Gebruik het volgende <b>tijdelijke wachtwoord</b> om in te loggen:</p>
            <p><code>{temporaryPassword}</code></p>
            <p>Verander je wachtwoord zodra je bent ingelogd.</p>");
                return new ResponseDto<UserDetailsDto>
                {
                    Success = true,
                    Message = "De gebruiker is succesvol aangemaakt",
                    Data = user.ToUserDetailsDto()
                };
            }
            catch
            {
                return new ResponseDto<UserDetailsDto>
                {
                    Success = true,
                    Message = "Het aanmaken van een gebruiker is mislukt",
                    Data = null
                };

            }
        }

        private string GenerateRandomPassword(int length = 12)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private string GenerateJwtToken(Entities.User user)
        {
            var securityKey = new SymmetricSecurityKey(
     Encoding.UTF8.GetBytes(_jwtSettings.Secret));

            var credentials = new SigningCredentials(
                securityKey, SecurityAlgorithms.HmacSha256);


            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
        new Claim(ClaimTypes.Role, user.UserRole.ToString()), 
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            var token = new JwtSecurityToken(
     issuer: _jwtSettings.Issuer,
     audience: _jwtSettings.Audience,
     claims: claims,
     expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
     signingCredentials: credentials
 );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}