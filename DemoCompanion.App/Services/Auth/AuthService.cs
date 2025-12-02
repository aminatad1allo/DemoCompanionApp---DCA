using DemoCompanion.Models.DTOs;
using System.Net.Http.Json;

namespace DemoCompanion.App.Services.Auth
{
    /// <summary>
    /// Provides authentication operations by calling the backend API.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;


        /// <summary>
        /// Initializes a new instance of AuthService using a named HttpClient.
        /// </summary>
        public AuthService(IHttpClientFactory httpClientFactory)

        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        /// <summary>
        /// Attempts to log in a user by sending login credentials to the API.
        /// </summary>
        /// <param name="loginDto">Contains the email and password.</param>
        /// <returns>A response with a JWT token if successful.</returns>
        public async Task<ResponseDto<TokenDto>> LoginAsync(LoginDto loginDto)
        {
            try
            {
                              
                var response = await _httpClient.PostAsJsonAsync("Auth/login", loginDto);

                var responseDto = await response.Content.ReadFromJsonAsync<ResponseDto<TokenDto>>();

                // Return parsed response or a fallback error response
                return responseDto ?? new ResponseDto<TokenDto>
                {
                    Success = false,
                    Message = "Geen geldige response van server.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<TokenDto>
                {
                    Success = false,
                    Message = $"Uitzondering tijdens het inloggen: {ex.Message}",
                    Data = null
                };
            }
        }

        /// <summary>
        /// Registers a new user by sending registration data to the API.
        /// </summary>
        /// <param name="registrationDto">Contains email, role, and name.</param>
        /// <returns>A response with created user details if successful.</returns>
        public async Task<ResponseDto<UserDetailsDto>> RegisterAsync(RegistrationDto registrationDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("Auth/register", registrationDto);

                var responseDto = await response.Content.ReadFromJsonAsync<ResponseDto<UserDetailsDto>>();

                return responseDto ?? new ResponseDto<UserDetailsDto>
                {
                    Success = false,
                    Message = "Geen geldige response van server.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<UserDetailsDto>
                {
                    Success = false,
                    Message = $"Uitzondering tijdens het refistreren van een gebruiker: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}
