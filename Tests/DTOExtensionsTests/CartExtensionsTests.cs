using DataModel.Entities;
using ServiceContracts.DTO;

namespace Tests.DTOExtensionsTests
{
    public class CartExtensionsTests
    {
        #region ToCartDTO

        [Fact]
        public void ToCartDTO_CartWithItems_ReturnsExpectedResult()
        {
            // Arrange
            Guid CART_ID = Guid.NewGuid();
            Guid USER_ID = Guid.NewGuid();
            Guid CART_ITEM_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            CartItem cartItem = new CartItem()
            {
                CartItemId = CART_ITEM_ID,
                CartId = CART_ID,
                TeaId = TEA_ID,
                Quantity = 1,
                Tea = new Tea() { TeaId = TEA_ID, Name = "Tea", Price = 1m }
            };
            Cart cart = new Cart()
            {
                CartId = CART_ID,
                UserId = USER_ID,
                Items = new List<CartItem>() { cartItem }
            };

            CartItemDTO cartItemDTO = new CartItemDTO()
            {
                CartItemId = CART_ITEM_ID,
                CartId = CART_ID,
                TeaId = TEA_ID,
                Quantity = 1,
                TeaName = "Tea",
                TeaPrice = 1m
            };
            CartDTO expectedCart = new CartDTO()
            {
                CartId = CART_ID,
                UserId = USER_ID,
                Items = new List<CartItemDTO>() { cartItemDTO }
            };

            // Act
            var actualCart = cart.ToCartDTO();

            // Assert
            Assert.Equivalent(expectedCart, actualCart, strict: true);
        }

        [Fact]
        public void ToCartDTO_CartWithoutItems_ReturnsEmptyItemsList()
        {
            // Arrange
            Cart cart = new Cart() { Items = new List<CartItem>() };

            // Act
            var actualCart = cart.ToCartDTO();

            // Assert
            Assert.Empty(actualCart.Items);
        }

        #endregion
    }
}