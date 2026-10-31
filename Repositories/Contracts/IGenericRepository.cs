namespace Repositories.Contracts
{
    public interface IGenericRepository<TEntity, Tkey> where TEntity : class
    {
        public Task<IQueryable<TEntity>> GetAllEntities();

        public Task<TEntity?> GetEntity(Tkey tkey);

        public Task<TEntity> AddEntity(TEntity entity);

        public Task<TEntity?> UpdateEntity(TEntity entity);

        public Task<bool> DeketeAllEntities();

        public Task<bool> DeleteEntity(TEntity entity);
    }
}