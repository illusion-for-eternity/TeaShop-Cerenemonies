using DataModel;
using DataModel.Entities;
using DataModel.IdentityEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Repositories.Contracts;

namespace Repositories
{
    public class CartRepository : GenericRepository<Cart, Guid?>, ICartRepository
    {
        public CartRepository(DataModelContext context) : base(context)
        {
        }

        public Task<Cart?> GetCartByUserId(Guid userId)
        {
            return _context.Set<Cart>().Include(p => p.Items).ThenInclude(item => item.Tea).FirstOrDefaultAsync(cart => cart.UserId == userId);
        }

        public async Task AddCartItem(CartItem cartItem)
        {
            await _context.Set<CartItem>().AddAsync(cartItem);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}