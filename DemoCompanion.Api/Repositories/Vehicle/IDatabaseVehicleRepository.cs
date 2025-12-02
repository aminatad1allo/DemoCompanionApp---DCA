namespace DemoCompanion.Api.Repositories.Vehicle
{
    public interface IDatabaseVehicleRepository : IAsyncCrudRepository<Entities.Vehicle>
    {
        Task<IEnumerable<Entities.Vehicle>> GetAllVehiclesAsync(int userId);
        Task<IEnumerable<Entities.Vehicle>> GetOnlineVehicleAsync(int userId);
    }
}