using DataModel;
using DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;

namespace Repositories
{
    public class TeaRepository : GenericRepository<Tea, Guid?>, ITeaRepository
    {
        public TeaRepository(DataModelContext context) : base(context)
        {
        }

        public override async Task<Tea?> GetEntity(Guid? tkey)
        {
            if (tkey == null)
            {
                return null;
            }
            return await _context.Set<Tea>().Include(k => k.Brand).FirstOrDefaultAsync(k => k.TeaId == tkey);
        }

        public override async Task<IQueryable<Tea>> GetAllEntities()
        {
            return _context.Set<Tea>().Include(k => k.Brand);
        }
    }
}