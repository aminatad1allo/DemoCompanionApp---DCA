using DemoCompanion.Models.DTOs;

namespace DemoCompanion.Api.Services.WebHostToken
{
    public interface IWebHostTokenService
    {
        Task<ResponseDto<string>> GetWebhostAccesToken(int organisationId);
        Task<string?> GetWebhostUserName(int organisationId);
    }
}
