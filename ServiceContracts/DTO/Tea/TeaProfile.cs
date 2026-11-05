using AutoMapper;
using TeaEntity = DataModel.Entities.Tea;

namespace ServiceContracts.DTO.Tea
{
    public class TeaProfile : Profile
    {
        public TeaProfile()
        {
            CreateMap<TeaEntity, TeaResponse>();
            CreateMap<TeaRequest, TeaEntity>();
            CreateMap<TeaResponse, TeaRequest>();
        }
    }
}