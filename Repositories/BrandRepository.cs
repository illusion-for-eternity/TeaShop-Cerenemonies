using DataModel;
using DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;

namespace Repositories
{
    public class BrandRepository : GenericRepository<Brand, Guid?>, IBrandRepository
    {
        public BrandRepository(DataModelContext context) : base(context)
        {
        }

        public override async Task<Brand?> GetEntity(Guid? tkey)
        {
            if (tkey == null)
            {
                return null;
            }
            return await _context.Set<Brand>().Include(k => k.Teas).FirstOrDefaultAsync(k => k.BrandId == tkey);
        }

        public override async Task<IQueryable<Brand>> GetAllEntities()
        {
            return _context.Set<Brand>().Include(k => k.Teas);
        }
    }
}