using System.Data.Common;
using DataModel.Entities;
using Moq;
using Repositories.Contracts;
using ServiceContracts.DTO;
using Services;

namespace Tests.ServicesTests
{
    public class CartServiceTests
    {
        private readonly Mock<ICartRepository> _cartrepo = new();
        private readonly Mock<ITeaRepository> _tearepo = new();

        private CartService CreateService()
        {
            return new CartService(_cartrepo.Object, _tearepo.Object);
        }

        #region AddItemToCart

        [Fact]
        public async Task AddItemToCart_CartDoesNotExist_ThrowsArgumentException()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart? cartFromGet = null;

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.AddItemToCart(USER_ID, TEA_ID));
        }

        [Fact]
        public async Task AddItemToCart_CartDoesNotExist_CallsTeaRepositoryNever()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart? cartFromGet = null;

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);

            // Act
            await Record.ExceptionAsync(() => service.AddItemToCart(USER_ID, TEA_ID));

            // Assert
            _tearepo.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task AddItemToCart_TeaAlreadyInCart_IncreasesQuantity()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            CartItem cartItem = new CartItem() { TeaId = TEA_ID, Quantity = 2 };
            Cart cartFromGet = new Cart() { UserId = USER_ID, Items = new List<CartItem>() { cartItem } };
            const int EXPECTED_QUANTITY = 3;

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _cartrepo.Setup(u => u.UpdateEntity(It.IsAny<Cart>())).ReturnsAsync(cartFromGet);

            // Act
            await service.AddItemToCart(USER_ID, TEA_ID);

            // Assert
            Assert.Equal(EXPECTED_QUANTITY, cartItem.Quantity);
        }

        [Fact]
        public async Task AddItemToCart_TeaAlreadyInCart_ReturnsExpectedResult()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Guid CART_ID = Guid.NewGuid();
            Guid CART_ITEM_ID = Guid.NewGuid();
            Tea tea = new Tea() { TeaId = TEA_ID, Name = "Tea", Price = 1m };
            CartItem cartItem = new CartItem()
            {
                CartItemId = CART_ITEM_ID,
                CartId = CART_ID,
                TeaId = TEA_ID,
                Tea = tea,
                Quantity = 2
            };

            Cart cartFromGet = new Cart()
            {
                CartId = CART_ID,
                UserId = USER_ID,
                Items = new List<CartItem>() { cartItem }
            };
            CartItemDTO expectedCartItem = new CartItemDTO()
            {
                CartItemId = CART_ITEM_ID,
                CartId = CART_ID,
                TeaId = TEA_ID,
                TeaName = "Tea",
                TeaPrice = 1m,
                Quantity = 3
            };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _cartrepo.Setup(u => u.UpdateEntity(It.IsAny<Cart>())).ReturnsAsync(cartFromGet);

            // Act
            var actualCartItem = await service.AddItemToCart(USER_ID, TEA_ID);

            // Assert
            Assert.Equivalent(expectedCartItem, actualCartItem, strict: true);
        }

        [Fact]
        public async Task AddItemToCart_TeaAlreadyInCart_CallsCartRepositoryUpdateEntityOnce()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart()
            {
                UserId = USER_ID,
                Items = new List<CartItem>() { new CartItem() { TeaId = TEA_ID, Quantity = 1 } }
            };

            _cartrepo.Setup(g => g.GetCartByUserId(It.IsAny<Guid>())).ReturnsAsync(cartFromGet);
            _cartrepo.Setup(u => u.UpdateEntity(It.IsAny<Cart>())).ReturnsAsync(cartFromGet);

            // Act
            await service.AddItemToCart(USER_ID, TEA_ID);

            // Assert
            _cartrepo.Verify(r => r.UpdateEntity(It.IsAny<Cart>()), Times.Once);
        }

        [Fact]
        public async Task AddItemToCart_TeaAlreadyInCart_CallsCartRepositoryAddCartItemNever()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart()
            {
                UserId = USER_ID,
                Items = new List<CartItem>() { new CartItem() { TeaId = TEA_ID, Quantity = 1 } }
            };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _cartrepo.Setup(u => u.UpdateEntity(It.IsAny<Cart>())).ReturnsAsync(cartFromGet);

            // Act
            await service.AddItemToCart(USER_ID, TEA_ID);

            // Assert
            _cartrepo.Verify(r => r.AddCartItem(It.IsAny<CartItem>()), Times.Never);
        }

        [Fact]
        public async Task AddItemToCart_NewTea_ReturnsExpectedResult()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Guid CART_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart()
            {
                CartId = CART_ID,
                UserId = USER_ID,
                Items = new List<CartItem>()
            };
            Tea teaFromGet = new Tea()
            {
                TeaId = TEA_ID,
                Name = "Tea",
                Price = 1m
            };
            CartItemDTO expectedCartItem = new CartItemDTO()
            {
                CartId = CART_ID,
                TeaId = TEA_ID,
                TeaName = "Tea",
                TeaPrice = 1m,
                Quantity = 1
            };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _tearepo.Setup(g => g.GetEntity(TEA_ID)).ReturnsAsync(teaFromGet);

            // Act
            var actualCartItem = await service.AddItemToCart(USER_ID, TEA_ID);
            expectedCartItem.CartItemId = actualCartItem.CartItemId;

            // Assert
            Assert.Equivalent(expectedCartItem, actualCartItem, strict: true);
        }

        [Fact]
        public async Task AddItemToCart_NewTea_GeneratesCartItemId()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();

            Cart cartFromGet = new Cart() { Items = new List<CartItem>() };
            Tea teaFromGet = new Tea() { TeaId = TEA_ID };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _tearepo.Setup(g => g.GetEntity(TEA_ID)).ReturnsAsync(teaFromGet);

            // Act
            await service.AddItemToCart(USER_ID, TEA_ID);

            // Assert
            _cartrepo.Verify(r => r.AddCartItem(It.Is<CartItem>(item => item.CartItemId != Guid.Empty)), Times.Once);
        }

        [Fact]
        public async Task AddItemToCart_NewTea_CallsCartRepositoryAddCartItemOnce()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart() { Items = new List<CartItem>() };
            Tea teaFromGet = new Tea() { TeaId = TEA_ID };
            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _tearepo.Setup(g => g.GetEntity(TEA_ID)).ReturnsAsync(teaFromGet);

            // Act
            await service.AddItemToCart(USER_ID, TEA_ID);

            // Assert
            _cartrepo.Verify(r => r.AddCartItem(It.IsAny<CartItem>()), Times.Once);
        }

        [Fact]
        public async Task AddItemToCart_TeaDoesNotExist_ThrowsArgumentException()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart()
            {
                Items = new List<CartItem>()
            };
            Tea? teaFromGet = null;

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _tearepo.Setup(g => g.GetEntity(TEA_ID)).ReturnsAsync(teaFromGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.AddItemToCart(USER_ID, TEA_ID));
        }

        [Fact]
        public async Task AddItemToCart_TeaDoesNotExist_CallsCartRepositoryAddCartItemNever()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart()
            {
                Items = new List<CartItem>()
            };
            Tea? teaFromGet = null;

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _tearepo.Setup(g => g.GetEntity(TEA_ID)).ReturnsAsync(teaFromGet);

            // Act
            await Record.ExceptionAsync(() => service.AddItemToCart(USER_ID, TEA_ID));

            // Assert
            _cartrepo.Verify(r => r.AddCartItem(It.IsAny<CartItem>()), Times.Never);
        }

        #endregion

        #region CreateCart

        [Fact]
        public async Task CreateCart_CartAlreadyExists_ReturnsExpectedResult()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid CART_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart() { CartId = CART_ID, UserId = USER_ID, Items = new List<CartItem>() };
            CartDTO expectedCart = new CartDTO() { CartId = CART_ID, UserId = USER_ID, Items = new List<CartItemDTO>() };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);

            // Act
            var actualCart = await service.CreateCart(USER_ID);

            // Assert
            Assert.Equivalent(expectedCart, actualCart, strict: true);
        }

        [Fact]
        public async Task CreateCart_CartAlreadyExists_CallsCartRepositoryAddEntityNever()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart() { UserId = USER_ID, };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);

            // Act
            await service.CreateCart(USER_ID);

            // Assert
            _cartrepo.Verify(r => r.AddEntity(It.IsAny<Cart>()), Times.Never);
        }

        [Fact]
        public async Task CreateCart_CartDoesNotExist_ReturnsExpectedUserId()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid CART_ID = Guid.NewGuid();
            Cart? cartFromGet = null;
            Cart cartFromAdd = new Cart() { CartId = CART_ID, UserId = USER_ID, Items = new List<CartItem>() };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _cartrepo.Setup(a => a.AddEntity(It.Is<Cart>(c => c.UserId == USER_ID))).ReturnsAsync(cartFromAdd);

            // Act
            var actualCart = await service.CreateCart(USER_ID);

            // Assert
            Assert.Equal(USER_ID, actualCart.UserId);
        }

        [Fact]
        public async Task CreateCart_CartDoesNotExist_GeneratesCartId()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Cart? cartFromGet = null;
            Cart cartFromAdd = new Cart();

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _cartrepo.Setup(a => a.AddEntity(It.IsAny<Cart>())).ReturnsAsync(cartFromAdd);

            // Act
            await service.CreateCart(USER_ID);

            // Assert
            _cartrepo.Verify(r => r.AddEntity(It.Is<Cart>(c => c.CartId != Guid.Empty)), Times.Once);
        }

        [Fact]
        public async Task CreateCart_CartDoesNotExist_CallsCartRepositoryAddEntityOnce()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Cart? cartFromGet = null;
            Cart cartFromAdd = new Cart();

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _cartrepo.Setup(a => a.AddEntity(It.IsAny<Cart>())).ReturnsAsync(cartFromAdd);

            // Act
            await service.CreateCart(USER_ID);

            // Assert
            _cartrepo.Verify(r => r.AddEntity(It.IsAny<Cart>()), Times.Once);
        }

        #endregion

        #region DeleteItemFromCart

        [Fact]
        public async Task DeleteItemFromCart_CartDoesNotExist_ThrowsArgumentException()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart? cartFromGet = null;

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.DeleteItemFromCart(USER_ID, TEA_ID));
        }

        [Fact]
        public async Task DeleteItemFromCart_CartItemExists_ReturnTrue()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart()
            {
                Items = new List<CartItem>() { new CartItem() { TeaId = TEA_ID } }
            };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _cartrepo.Setup(u => u.UpdateEntity(It.IsAny<Cart>())).ReturnsAsync(cartFromGet);

            // Act
            var actual = await service.DeleteItemFromCart(USER_ID, TEA_ID);

            // Assert
            Assert.True(actual);
        }

        [Fact]
        public async Task DeleteItemFromCart_CartItemDoesNotExist_ReturnFalse()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart() { Items = new List<CartItem>() };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);

            // Act
            var actual = await service.DeleteItemFromCart(USER_ID, TEA_ID);

            // Assert
            Assert.False(actual);
        }

        [Fact]
        public async Task DeleteItemFromCart_CartItemExists_RemovesExpectedCartItem()
        {
            // Arrange
            var service = CreateService();

            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Guid ANOTHER_TEA_ID = Guid.NewGuid();
            CartItem cartItemToDelete = new CartItem() { TeaId = TEA_ID, };
            CartItem anotherCartItem = new CartItem() { TeaId = ANOTHER_TEA_ID };
            Cart cartFromGet = new Cart()
            {
                Items = new List<CartItem>() { anotherCartItem, cartItemToDelete }
            };
            List<CartItem> expectedItems = new List<CartItem>() { new CartItem() { TeaId = ANOTHER_TEA_ID } };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _cartrepo.Setup(u => u.UpdateEntity(It.Is<Cart>(c =>
            c.Items.FirstOrDefault(i => i.TeaId == TEA_ID) == null))).ReturnsAsync(cartFromGet);

            // Act
            await service.DeleteItemFromCart(USER_ID, TEA_ID);

            // Assert
            Assert.Equivalent(expectedItems, cartFromGet.Items, strict: true);
        }

        [Fact]
        public async Task DeleteItemFromCart_CartItemExists_CallsCartRepositoryUpdateEntityOnce()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart()
            {
                Items = new List<CartItem>() { new CartItem() { TeaId = TEA_ID } }
            };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);
            _cartrepo.Setup(u => u.UpdateEntity(It.IsAny<Cart>())).ReturnsAsync(cartFromGet);

            // Act
            await service.DeleteItemFromCart(USER_ID, TEA_ID);

            // Assert
            _cartrepo.Verify(r => r.UpdateEntity(It.IsAny<Cart>()), Times.Once);
        }

        [Fact]
        public async Task DeleteItemFromCart_CartItemDoesNotExist_CallsCartRepositoryUpdateEntityNever()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart() { Items = new List<CartItem>() };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);

            // Act
            await service.DeleteItemFromCart(USER_ID, TEA_ID);

            // Assert
            _cartrepo.Verify(r => r.UpdateEntity(It.IsAny<Cart>()), Times.Never);
        }

        #endregion

        #region GetCart

        [Fact]
        public async Task GetCart_CartExists_ReturnsExpectedResult()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid CART_ID = Guid.NewGuid();
            Guid CART_ITEM_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart()
            {
                CartId = CART_ID,
                UserId = USER_ID,
                Items = new List<CartItem>() { new CartItem() { CartItemId = CART_ITEM_ID } }
            };
            CartDTO expectedCart = new CartDTO()
            {
                CartId = CART_ID,
                UserId = USER_ID,
                Items = new List<CartItemDTO>() { new CartItemDTO() { CartItemId = CART_ITEM_ID, } }
            };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);

            // Act
            var actualCart = await service.GetCart(USER_ID);

            // Assert
            Assert.Equivalent(expectedCart, actualCart, strict: true);
        }

        [Fact]
        public async Task GetCart_CartDoesNotExist_ThrowsArgumentException()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Cart? cartFromGet = null;

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.GetCart(USER_ID));
        }

        [Fact]
        public async Task GetCart_CallsCartRepositoryGetCartByUserIdOnce()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart();
            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);

            // Act
            await service.GetCart(USER_ID);

            // Assert
            _cartrepo.Verify(r => r.GetCartByUserId(It.IsAny<Guid>()), Times.Once);
        }

        #endregion

        #region UpdateItemQuantity

        [Fact]
        public async Task UpdateItemQuantity_CartDoesNotExist_ThrowsArgumentException()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            const int QUANTITY = 1;
            Cart? cartFromGet = null;

            _cartrepo.Setup(g => g.GetCartByUserId(It.Is<Guid>(id => id == USER_ID))).ReturnsAsync(cartFromGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateItemQuantity(USER_ID, TEA_ID, QUANTITY));
        }

        [Fact]
        public async Task UpdateItemQuantity_PositiveQuantity_ReturnsExpectedItemQuantity()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            const int QUANTITY_TO_ADD = 1;
            CartItem cartItem = new CartItem() { TeaId = TEA_ID, Quantity = 2 };
            Cart cartFromGet = new Cart() { Items = new List<CartItem>() { cartItem } };
            const int EXPECTED_QUANTITY = 3;

            _cartrepo.Setup(g => g.GetCartByUserId(It.Is<Guid>(id => id == USER_ID))).ReturnsAsync(cartFromGet);
            _cartrepo.Setup(u => u.UpdateEntity(It.IsAny<Cart>())).ReturnsAsync(cartFromGet);

            // Act
            await service.UpdateItemQuantity(USER_ID, TEA_ID, QUANTITY_TO_ADD);

            // Assert
            Assert.Equal(EXPECTED_QUANTITY, cartItem.Quantity);
        }

        [Fact]
        public async Task UpdateItemQuantity_NegativeQuantity_ReturnsExpectedItemQuantity()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            const int QUANTITY_TO_SUBTRACT = -1;
            CartItem cartItem = new CartItem() { TeaId = TEA_ID, Quantity = 2 };
            const int EXPECTED_QUANTITY = 1;
            Cart cartFromGet = new Cart() { Items = new List<CartItem>() { cartItem } };

            _cartrepo.Setup(g => g.GetCartByUserId(It.Is<Guid>(id => id == USER_ID))).ReturnsAsync(cartFromGet);
            _cartrepo.Setup(u => u.UpdateEntity(It.IsAny<Cart>())).ReturnsAsync(cartFromGet);

            // Act
            await service.UpdateItemQuantity(USER_ID, TEA_ID, QUANTITY_TO_SUBTRACT);

            // Assert
            Assert.Equal(EXPECTED_QUANTITY, cartItem.Quantity);
        }

        [Fact]
        public async Task UpdateItemQuantity_ValidQuantity_CallsCartRepositoryUpdateEntityOnce()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            const int QUANTITY_TO_ADD = 1;
            Cart cartFromGet = new Cart()
            {
                Items = new List<CartItem>() { new CartItem() { TeaId = TEA_ID, Quantity = 1 } }
            };

            _cartrepo.Setup(g => g.GetCartByUserId(It.Is<Guid>(id => id == USER_ID))).ReturnsAsync(cartFromGet);
            _cartrepo.Setup(u => u.UpdateEntity(It.IsAny<Cart>())).ReturnsAsync(cartFromGet);

            // Act
            await service.UpdateItemQuantity(USER_ID, TEA_ID, QUANTITY_TO_ADD);

            // Assert
            _cartrepo.Verify(r => r.UpdateEntity(It.IsAny<Cart>()), Times.Once);
        }

        [Fact]
        public async Task UpdateItemQuantity_CartItemDoesNotExist_ThrowsArgumentException()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart() { Items = new List<CartItem>() };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateItemQuantity(USER_ID, TEA_ID, 1));
        }

        [Fact]
        public async Task UpdateItemQuantity_CartItemDoesNotExist_CallsCartRepositoryUpdateEntityNever()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart() { Items = new List<CartItem>() };

            _cartrepo.Setup(g => g.GetCartByUserId(USER_ID)).ReturnsAsync(cartFromGet);

            // Act
            await Record.ExceptionAsync(() => service.UpdateItemQuantity(USER_ID, TEA_ID, 1));

            // Assert
            _cartrepo.Verify(r => r.UpdateEntity(It.IsAny<Cart>()), Times.Never);
        }

        [Fact]
        public async Task UpdateItemQuantity_ResultingQuantityLessThanOne_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            const int QUANTITY_TO_SUBTRACT = -1;
            Cart cartFromGet = new Cart()
            {
                Items = new List<CartItem>() { new CartItem() { TeaId = TEA_ID, Quantity = 1 } }
            };

            _cartrepo.Setup(g => g.GetCartByUserId(It.Is<Guid>(id => id == USER_ID))).ReturnsAsync(cartFromGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.UpdateItemQuantity(USER_ID, TEA_ID, QUANTITY_TO_SUBTRACT));
        }

        [Fact]
        public async Task UpdateItemQuantity_ResultingQuantityLessThanOne_DoesNotModifyCartItem()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Guid TEA_ID = Guid.NewGuid();
            const int QUANTITY_TO_SUBTRACT = -1;
            CartItem cartItem = new CartItem() { TeaId = TEA_ID, Quantity = 1 };
            Cart cartFromGet = new Cart() { Items = new List<CartItem>() { cartItem } };
            const int EXPECTED_QUANTITY = 1;

            _cartrepo.Setup(g => g.GetCartByUserId(It.Is<Guid>(id => id == USER_ID))).ReturnsAsync(cartFromGet);

            // Act
            await Record.ExceptionAsync(() => service.UpdateItemQuantity(USER_ID, TEA_ID, QUANTITY_TO_SUBTRACT));

            // Assert
            Assert.Equal(EXPECTED_QUANTITY, cartItem.Quantity);
        }

        #endregion

        #region ClearCart

        [Fact]
        public async Task ClearCart_CartDoesNotExist_ThrowsArgumentException()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Cart? cartFromGet = null;
            _cartrepo.Setup(g => g.GetCartByUserId(It.Is<Guid>(id => id == USER_ID))).ReturnsAsync(cartFromGet);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => service.ClearCart(USER_ID));
        }

        [Fact]
        public async Task ClearCart_CartWithItems_RemovesAllCartItems()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();

            Cart cartFromGet = new Cart() { Items = new List<CartItem>() { new CartItem() } };

            _cartrepo.Setup(g => g.GetCartByUserId(It.Is<Guid>(id => id == USER_ID))).ReturnsAsync(cartFromGet);

            // Act
            await service.ClearCart(USER_ID);

            // Assert
            Assert.Empty(cartFromGet.Items);
        }

        [Fact]
        public async Task ClearCart_CartExists_CallsCartRepositorySaveChangesAsyncOnce()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Cart cartFromGet = new Cart() { Items = new List<CartItem>() { new CartItem() } };

            _cartrepo.Setup(g => g.GetCartByUserId(It.Is<Guid>(id => id == USER_ID))).ReturnsAsync(cartFromGet);

            // Act
            await service.ClearCart(USER_ID);

            // Assert
            _cartrepo.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task ClearCart_CartDoesNotExist_CallsCartRepositorySaveChangesAsyncNever()
        {
            // Arrange
            var service = CreateService();
            Guid USER_ID = Guid.NewGuid();
            Cart? cartFromGet = null;

            _cartrepo.Setup(g => g.GetCartByUserId(It.Is<Guid>(id => id == USER_ID))).ReturnsAsync(cartFromGet);

            // Act
            await Record.ExceptionAsync(() => service.ClearCart(USER_ID));

            // Assert
            _cartrepo.Verify(r => r.SaveChangesAsync(), Times.Never);
        }

        #endregion
    }
}