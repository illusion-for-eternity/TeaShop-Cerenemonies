using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using DataModel.Entities;
using Repositories.Contracts;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.DTO.Tea;
using ServiceContracts.ServiceContracts;

namespace Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;

        private readonly ITeaRepository _teaRepository;

        private readonly IMapper _mapper;

        public CartService(ICartRepository cartRepository, IMapper mapper, ITeaRepository teaRepository)
        {
            _cartRepository = cartRepository;
            _mapper = mapper;
            _teaRepository = teaRepository;
        }

        public async Task<CartItemDTO> AddItemToCart(Guid userId, Guid teaId)
        {
            Cart? cart = await _cartRepository.GetCartByUserId(userId);
            if (cart == null)
            {
                throw new ArgumentException("Cart is not found");
            }

            CartItem? cartItem = cart.Items.FirstOrDefault(item => item.TeaId == teaId);
            if (cartItem != null)
            {
                cartItem.Quantity++;
                await _cartRepository.UpdateEntity(cart);
                return _mapper.Map<CartItemDTO>(cartItem);
            }

            CartItem newCartItem = new CartItem
            {
                CartItemId = Guid.NewGuid(),
                CartId = cart.CartId,
                TeaId = teaId,
                Quantity = 1
            };

            await _cartRepository.AddCartItem(newCartItem);
            CartItemDTO cartItemDTO = _mapper.Map<CartItemDTO>(newCartItem);
            Tea? tea = await _teaRepository.GetEntity(teaId);
            if (tea == null)
            {
                throw new ArgumentException("Tea is not found");
            }
            cartItemDTO.TeaName = tea.Name;
            cartItemDTO.TeaPrice = tea.Price;
            return cartItemDTO;
        }

        public async Task<CartDTO> CreateCart(Guid userId)
        {
            Cart? cartFromGet = await _cartRepository.GetCartByUserId(userId);
            if (cartFromGet != null)
            {
                return _mapper.Map<CartDTO>(cartFromGet);
            }

            Cart cart = new Cart
            {
                CartId = Guid.NewGuid(),
                UserId = userId
            };
            Cart cartFromAdd = await _cartRepository.AddEntity(cart);

            return _mapper.Map<CartDTO>(cartFromAdd);
        }

        public async Task<bool> DeleteItemFromCart(Guid userId, Guid teaId)
        {
            Cart? cart = await _cartRepository.GetCartByUserId(userId);
            if (cart == null)
            {
                throw new ArgumentException("Cart is not found");
            }

            CartItem? cartItem = cart.Items.FirstOrDefault(item => item.TeaId == teaId);
            if (cartItem != null)
            {
                cart.Items.Remove(cartItem);
                await _cartRepository.UpdateEntity(cart);
                return true;
            }

            return false;
        }

        public async Task<CartDTO> GetCart(Guid userId)
        {
            Cart? cart = await _cartRepository.GetCartByUserId(userId);
            if (cart == null)
            {
                throw new ArgumentException("Cart is not found");
            }

            return _mapper.Map<CartDTO>(cart);
        }

        public async Task<CartItemDTO> UpdateItemQuantity(Guid userId, Guid teaId, int quantity)
        {
            Cart? cart = await _cartRepository.GetCartByUserId(userId);
            if (cart == null)
            {
                throw new ArgumentException("Cart is not found");
            }

            CartItem? cartItem = cart.Items.FirstOrDefault(item => item.TeaId == teaId);
            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            await _cartRepository.UpdateEntity(cart);

            return _mapper.Map<CartItemDTO>(cartItem);
        }

        public async Task ClearCart(Guid userId)
        {
            Cart? cart = await _cartRepository.GetCartByUserId(userId);

            if (cart == null)
            {
                throw new ArgumentException("Cart is not found");
            }

            cart.Items.Clear();

            await _cartRepository.SaveChangesAsync();
        }
    }
}