using ServiceContracts.DTO;
using ServiceContracts.DTO.Tea;

namespace ServiceContracts
{
    namespace ServiceContracts
    {
        public interface ICartService
        {
            Task<CartDTO> CreateCart(Guid userId);

            Task<CartDTO> GetCart(Guid userId);

            Task<CartItemDTO> AddItemToCart(Guid userId, Guid teaId);

            Task<bool> DeleteItemFromCart(Guid userId, Guid teaId);

            Task<CartItemDTO> UpdateItemQuantity(Guid userId, Guid teaId, int quantity);

            Task ClearCart(Guid userId);
        }
    }
}