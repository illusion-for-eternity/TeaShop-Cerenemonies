using ServiceContracts.DTO;

namespace Tests;

public class CartItemDTOTests
{
    [Fact]
    public void Price_CartItemWithQuantityAndTeaPrice_ReturnsExpectedPrice()
    {
        // Arrange
        CartItemDTO cartItem = new CartItemDTO() { Quantity = 3, TeaPrice = 125.50m };

        const decimal EXPECTED_PRICE = 376.50m;

        // Act
        var actualPrice = cartItem.Price;

        // Assert
        Assert.Equal(EXPECTED_PRICE, actualPrice);
    }
}