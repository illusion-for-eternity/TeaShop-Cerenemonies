using DataModel.Entities;

namespace ServiceContracts.DTO
{
    public static class CartExtensions
    {
        public static CartDTO ToCartDTO(this Cart cart)
        {
            return new CartDTO
            {
                CartId = cart.CartId,
                UserId = cart.UserId,
                Items = cart.Items.Select(item => item.ToCartItemDTO()).ToList()
            };
        }
    }
}