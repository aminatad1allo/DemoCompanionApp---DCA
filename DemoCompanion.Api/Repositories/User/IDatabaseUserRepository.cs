using DemoCompanion.Api.Entities;

namespace DemoCompanion.Api.Repositories.User
{
    public interface IDatabaseUserRepository : IAsyncCrudRepository<Entities.User>
    {
        Task<Entities.User?> GetByEmailAsync(string email);
        Task<bool> CheckIfEmailExistsAsync(string email);
    }
}