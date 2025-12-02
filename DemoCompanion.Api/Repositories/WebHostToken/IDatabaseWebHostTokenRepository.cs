
using DemoCompanion.Api.Entities;
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.Api.Repositories.WebHostToken
{
    public interface IDatabaseWebHostTokenRepository : IAsyncCrudRepository<IntergrationToken>
    {
        Task<string?> GetUserNameAsync(int organisationId);
        Task<ResponseDto<string>> SaveTokenAsync(IntergrationToken TokenDetails);
    }
}
