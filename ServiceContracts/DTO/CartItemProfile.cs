using AutoMapper;
using CartItemEntity = DataModel.Entities.CartItem;

namespace ServiceContracts.DTO.Tea
{
    public class CartItemDTOProfile : Profile
    {
        public CartItemDTOProfile()
        {
            CreateMap<CartItemDTO, CartItemEntity>();
            CreateMap<CartItemEntity, CartItemDTO>();
        }
    }
}