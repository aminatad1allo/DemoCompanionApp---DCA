using DemoCompanion.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace DemoCompanion.Api.Repositories.Vehicle
{
    public class DatabaseVehicleRepository : DatabaseRepository<Entities.Vehicle>, IDatabaseVehicleRepository
    {
        private readonly DemoCompanionDbContext _context;

        public DatabaseVehicleRepository(DemoCompanionDbContext context) : base(context)
        {
            _context = context;
        }

        protected override DbSet<Entities.Vehicle> GetTable()
        {
            return _context.Vehicle;
        }

        public async Task<IEnumerable<Entities.Vehicle>> GetAllVehiclesAsync(int userId)
        {
            var vehicles = await _context.Vehicle
       .Where(t => t.UserId == userId)
       .ToListAsync();

            return vehicles;
        }

        public async Task<IEnumerable<Entities.Vehicle>> GetOnlineVehicleAsync(int userId)
        {
            var vehicles = await _context.Vehicle

        //.Where(t => t.UserId == userId && t.IsOnline == true)
        .Where(t => t.UserId == userId)
.Where(t => EF.Property<bool>(t, "IsOnline") == true)

       .ToListAsync();
            foreach (var v in vehicles)
            {
                Console.WriteLine($"{v.VehicleId} - {v.LicensePlate} - Online: {v.IsOnline}");
            }

            return vehicles;
        }
    }
}