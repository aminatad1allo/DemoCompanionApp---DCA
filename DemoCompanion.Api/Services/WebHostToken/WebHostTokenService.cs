using DemoCompanion.Api.Entities;
using DemoCompanion.Api.Repositories.WebHostToken;
using DemoCompanion.Models.DTOs;
using DemoCompanion.Models.Webhost;
using System.Text.Json;

namespace DemoCompanion.Api.Services.WebHostToken
{
    public class WebHostTokenService : IWebHostTokenService
    {

        private readonly IDatabaseWebHostTokenRepository _databaseWebHostTokenRepository;
        private readonly HttpClient _httpClient;

        public WebHostTokenService(IDatabaseWebHostTokenRepository databaseWebHostTokenRepository, HttpClient httpClient)
        {
            _databaseWebHostTokenRepository = databaseWebHostTokenRepository;
            _httpClient = httpClient;
        }
 
        /* Todo: 
        Code opsplitsen (Single responsibility) (functie moet kleiner, httpClient moet los)
        WW in een omgevingsvarible plaatsen 
        de request settings kunnen in een configfile
        ReadMe aanvullen
        )*/


        public async Task<string?> GetWebhostUserName(int organisationId)
        {
            string? userName = await _databaseWebHostTokenRepository.GetUserNameAsync(organisationId);
            return userName ?? null;
        }

        public async Task<string?> SaveToken(IntergrationToken TokenDetails)
        {
            await _databaseWebHostTokenRepository.SaveTokenAsync(TokenDetails);
            return "saved" ?? null;
        }

        public async Task<ResponseDto<string>> GetWebhostAccesToken(int organisationId)
        {
            var userName = await GetWebhostUserName(organisationId);
            if (userName is null)
                return new ResponseDto<string> { Success = false, Message = "Geen gebruikersnaam gevonden die nodig is voor de webhost." };

            var values = new Dictionary<string, string>
        {
            { "grant_type", "password" },
            { "username", userName },
            { "password", "" },// ww opslaan in de omgevingsvariable 
            { "client_id", "ExternalClient" }
        };

            var content = new FormUrlEncodedContent(values);

            var authUrl = Environment.GetEnvironmentVariable("FETCH_TOKEN_URL");

            var response = await _httpClient.PostAsync(authUrl, content);

            //var response = await _httpClient.PostAsync("https://services.cabmandata.com/authentication/connect/token", content);

            if (!response.IsSuccessStatusCode)
            {
                var errorJson = await response.Content.ReadAsStringAsync();
                return new ResponseDto<string> { Success = false, Message = $"Fout bij ophalen token: {errorJson}" };
            }

            var json = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonSerializer.Deserialize<GetTokenResponse>(json);
            if (tokenResponse is not null)
            {
                var tokenDetails = new IntergrationToken
                {
                    OrganisationId = organisationId,
                    AccessToken = tokenResponse.AccessToken,
                    RefreshToken = tokenResponse.RefreshToken,
                    UpdatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow + TimeSpan.FromSeconds(tokenResponse.ExpiresIn),
                    ExpiresIn = tokenResponse.ExpiresIn,
                    Scope = tokenResponse.Scope,
                    Status = "Active"
                };

                await SaveToken(tokenDetails);

            }
            else { return new ResponseDto<string> { Success = false, Message = $"Het token is leeg" }; }

            
                return new ResponseDto<string> { Success = true, Message = "Token succesvol opgehaald en opgeslagen." };

        }

    }
}
