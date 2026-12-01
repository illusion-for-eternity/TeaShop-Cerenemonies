using DataModel.Entities;
using DataModel.IdentityEntities;

namespace Repositories.Contracts
{
    public interface ICartRepository : IGenericRepository<Cart, Guid?>
    {
        Task<Cart?> GetCartByUserId(Guid userId);

        Task AddCartItem(CartItem cartItem);
        Task SaveChangesAsync();
    }
}