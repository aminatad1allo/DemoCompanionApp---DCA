using DemoCompanion.Api.Data;
using DemoCompanion.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace DemoCompanion.Api.Repositories
{
    public abstract class DatabaseRepository<TEntity>(DemoCompanionDbContext context) : IAsyncCrudRepository<TEntity>
    where TEntity : class

    {
        protected DbSet<TEntity> Table => GetTable();
        protected abstract DbSet<TEntity> GetTable();

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await Table.ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await Table.FindAsync(id);
        }

        public async Task Add(TEntity entity)
        {
            await Table.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task Update(TEntity entity)
        {
            Table.Update(entity);
            await context.SaveChangesAsync();
        }

        public async Task Remove(TEntity entity)
        {
            Table.Remove(entity);
            await context.SaveChangesAsync();
        }
    }
}