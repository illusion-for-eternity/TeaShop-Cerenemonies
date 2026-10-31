using AutoMapper;
using BrandEntity = DataModel.Entities.Brand;

namespace ServiceContracts.DTO.Brand
{
    public class BrandProfile : Profile
    {
        public BrandProfile()
        {
            CreateMap<BrandEntity, BrandResponse>();
            CreateMap<BrandRequest, BrandEntity>();
        }
    }
}