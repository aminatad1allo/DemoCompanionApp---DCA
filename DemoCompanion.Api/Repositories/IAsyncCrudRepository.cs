namespace DemoCompanion.Api.Repositories
{
    public interface IAsyncCrudRepository<TEntity>
    {
        public Task<IEnumerable<TEntity>> GetAllAsync();
        public Task<TEntity?> GetByIdAsync(int id);
        public Task Add(TEntity entity);
        public Task Update(TEntity entity);
        public Task Remove(TEntity entity);
    }
}
