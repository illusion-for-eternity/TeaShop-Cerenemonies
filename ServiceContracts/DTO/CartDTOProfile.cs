using AutoMapper;
using CartEntity = DataModel.Entities.Cart;

namespace ServiceContracts.DTO.Tea
{
    public class CartDTOProfile : Profile
    {
        public CartDTOProfile()
        {
            CreateMap<CartDTO, CartEntity>();
            CreateMap<CartEntity, CartDTO>();
        }
    }
}