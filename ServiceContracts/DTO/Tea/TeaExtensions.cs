using TeaEntity = DataModel.Entities.Tea;
using ServiceContracts.DTO.Brand;

namespace ServiceContracts.DTO.Tea
{
    public static class TeaExtensions
    {
        public static TeaEntity ToTea(this TeaRequest request)
        {
            return new TeaEntity
            {
                TeaId = request.TeaId,
                Name = request.Name,
                Type = request.Type,
                Origin = request.Origin,
                SizeInGrams = request.SizeInGrams,
                HealthBenefit = request.HealthBenefit,
                Ingridients = request.Ingridients,
                Price = request.Price,
                BrandId = request.BrandId ?? Guid.Empty
            };
        }

        public static TeaResponse ToTeaResponse(this TeaEntity tea)
        {
            return new TeaResponse
            {
                TeaId = tea.TeaId,
                Name = tea.Name,
                Type = tea.Type,
                Origin = tea.Origin,
                SizeInGrams = tea.SizeInGrams,
                HealthBenefit = tea.HealthBenefit,
                Ingridients = tea.Ingridients,
                Price = tea.Price,
                Brand = tea.Brand?.ToBrandResponse()
            };
        }

        public static TeaRequest ToTeaRequest(this TeaResponse response)
        {
            return new TeaRequest
            {
                TeaId = response.TeaId,
                Name = response.Name,
                Type = response.Type,
                Origin = response.Origin,
                SizeInGrams = response.SizeInGrams,
                HealthBenefit = response.HealthBenefit,
                Ingridients = response.Ingridients,
                Price = response.Price,
                BrandId = response.Brand?.BrandId
            };
        }
    }
}