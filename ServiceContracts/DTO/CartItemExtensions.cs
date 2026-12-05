using DataModel.Entities;

namespace ServiceContracts.DTO
{
    public static class CartItemExtensions
    {
        public static CartItemDTO ToCartItemDTO(this CartItem item)
        {
            return new CartItemDTO
            {
                CartItemId = item.CartItemId,
                CartId = item.CartId,
                TeaId = item.TeaId,
                Quantity = item.Quantity,
                TeaName = item.Tea?.Name,
                TeaPrice = item.Tea?.Price ?? 0m
            };
        }
    }
}