using DemoCompanion.Api.Data;
using DemoCompanion.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemoCompanion.Api.Repositories.User
{
    public class DatabaseUserRepository : DatabaseRepository<Entities.User>, IDatabaseUserRepository
    {
        private readonly DemoCompanionDbContext _context;

        public DatabaseUserRepository(DemoCompanionDbContext context) : base(context)
        {
            _context = context;
        }

        protected override DbSet<Entities.User> GetTable()
        {
            return _context.User;
        }

        public async Task<Entities.User?> GetByEmailAsync(string email)
        => await _context.User.SingleOrDefaultAsync(u => u.Email == email);

        public async Task<bool> CheckIfEmailExistsAsync(string email)
        => await _context.User.AnyAsync(u => u.Email == email);

    }
}