using DataModel.Entities;
using ServiceContracts.DTO;

namespace Tests.DTOExtensionsTests
{
    public class CartItemExtensionsTests
    {
        #region ToCartItemDTO

        [Fact]
        public void ToCartItemDTO_CartItemWithTea_ReturnsExpectedResult()
        {
            // Arrange
            Guid CART_ITEM_ID = Guid.NewGuid();
            Guid CART_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            CartItem cartItem = new CartItem()
            {
                CartItemId = CART_ITEM_ID,
                CartId = CART_ID,
                TeaId = TEA_ID,
                Quantity = 1,
                Tea = new Tea()
                {
                    TeaId = TEA_ID,
                    Name = "Tea",
                    Price = 1m
                }
            };
            CartItemDTO expectedCartItem = new CartItemDTO()
            {
                CartItemId = CART_ITEM_ID,
                CartId = CART_ID,
                TeaId = TEA_ID,
                Quantity = 1,
                TeaName = "Tea",
                TeaPrice = 1m
            };

            // Act
            var actualCartItem = cartItem.ToCartItemDTO();

            // Assert
            Assert.Equivalent(expectedCartItem, actualCartItem, strict: true);
        }

        [Fact]
        public void ToCartItemDTO_CartItemWithoutTea_ReturnsExpectedResult()
        {
            // Arrange
            Guid CART_ITEM_ID = Guid.NewGuid();
            Guid CART_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            CartItem cartItem = new CartItem()
            {
                CartItemId = CART_ITEM_ID,
                CartId = CART_ID,
                TeaId = TEA_ID,
                Quantity = 1,
                Tea = null
            };
            CartItemDTO expectedCartItem = new CartItemDTO()
            {
                CartItemId = CART_ITEM_ID,
                CartId = CART_ID,
                TeaId = TEA_ID,
                Quantity = 1,
                TeaName = null,
                TeaPrice = 0m
            };

            // Act
            var actualCartItem = cartItem.ToCartItemDTO();

            // Assert
            Assert.Equivalent(expectedCartItem, actualCartItem, strict: true);
        }

        #endregion
    }
}