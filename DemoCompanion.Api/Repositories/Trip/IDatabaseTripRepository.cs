namespace DemoCompanion.Api.Repositories.Trip
{
    public interface IDatabaseTripRepository : IAsyncCrudRepository<Entities.Trip>
    {
        Task<IEnumerable<Entities.Trip>> GetAllTripsAsync(int userId);
    }
}