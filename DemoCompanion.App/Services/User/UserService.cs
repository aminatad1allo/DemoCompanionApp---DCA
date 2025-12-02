
using DemoCompanion.App.Services.Auth;
using DemoCompanion.Models.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace DemoCompanion.App.Services.User
{
    /// <summary>
    /// Handles user-related API calls such as changing passwords.
    /// </summary>
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;
        private readonly ISessionService _sessionService;

        /// <summary>
        /// Initializes the UserService with an HttpClient and session service for authentication.
        /// </summary>
        public UserService(IHttpClientFactory httpClientFactory, ISessionService sessionService)

        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
            _sessionService = sessionService;
        }

        /// <summary>
        /// Updates the current user's password by sending a PATCH request to the backend.
        /// Attaches the JWT token for authorization.
        /// </summary>
        public async Task<ResponseDto<string>> UpdatePasswordAsync(ChangePasswordDto changePasswordDto)
        {
            try
            {
                string token = _sessionService.JwtToken!;
                _httpClient.DefaultRequestHeaders.Authorization =
           new AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.PatchAsJsonAsync("User/ChangePassword", changePasswordDto);

                var responseDto = await response.Content.ReadFromJsonAsync<ResponseDto<string>>();

                return responseDto ?? new ResponseDto<string>
                {
                    Success = false,
                    Message = "Geen geldige response van server.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<string>
                {
                    Success = false,
                    Message = $"Uitzondering tijdens de wachtwoord wijziging: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}
