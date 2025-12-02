using DemoCompanion.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace DemoCompanion.Api.Repositories.Trip
{
    public class DatabaseTripRepository : DatabaseRepository<Entities.Trip>, IDatabaseTripRepository
    {
        private readonly DemoCompanionDbContext _context;

        public DatabaseTripRepository(DemoCompanionDbContext context) : base(context)
        {
            _context = context;
        }

        protected override DbSet<Entities.Trip> GetTable()
        {
            return _context.Trip;
        }

        public async Task<IEnumerable<Entities.Trip>> GetAllTripsAsync(int userId)
        {


            var trips = await _context.Trip
    .Where(t => t.UserId == userId)
    .Include(t => t.Vehicle) 
    .ToListAsync();


            return trips;
        }
    }
}