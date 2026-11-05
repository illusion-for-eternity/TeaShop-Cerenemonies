using DataModel;
using Repositories.Contracts;

namespace Repositories
{
    public class GenericRepository<TEntity, Tkey> : IGenericRepository<TEntity, Tkey> where TEntity : class
    {
        protected readonly DataModelContext _context;

        public GenericRepository(DataModelContext context)
        {
            _context = context;
        }

        public virtual async Task<TEntity> AddEntity(TEntity entity)
        {
            await _context.Set<TEntity>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task<bool> DeketeAllEntities()
        {
            TEntity[] allEntities = _context.Set<TEntity>().ToArray();
            _context.Set<TEntity>().RemoveRange(allEntities);
            await _context.SaveChangesAsync();
            return true;
        }

        public virtual async Task<bool> DeleteEntity(TEntity entity)
        {
            _context.Set<TEntity>().Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public virtual async Task<IQueryable<TEntity>> GetAllEntities()
        {
            return _context.Set<TEntity>();
        }

        public virtual async Task<TEntity?> GetEntity(Tkey? tkey)
        {
            if (tkey == null)
            {
                return null;
            }
            return await _context.Set<TEntity>().FindAsync(tkey);
        }

        public virtual async Task<TEntity> UpdateEntity(TEntity entity)
        {
            _context.Set<TEntity>().Update(entity);

            await _context.SaveChangesAsync();
            return entity;
        }
    }
}