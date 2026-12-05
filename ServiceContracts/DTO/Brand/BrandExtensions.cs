using BrandEntity = DataModel.Entities.Brand;
using ServiceContracts.DTO.Tea;

namespace ServiceContracts.DTO.Brand
{
    public static class BrandExtensions
    {
        public static BrandEntity ToBrand(this BrandRequest request)
        {
            return new BrandEntity
            {
                BrandId = request.BrandId,
                Name = request.Name,
                Country = request.Country,
                Founded = request.Founded
            };
        }

        public static BrandResponse ToBrandResponse(
            this BrandEntity brand, bool includeTeas = false)
        {
            return new BrandResponse
            {
                BrandId = brand.BrandId,
                Name = brand.Name,
                Country = brand.Country,
                Founded = brand.Founded,

                Teas = includeTeas
                    ? brand.Teas?
                        .Select(tea => tea.ToTeaResponse())
                        .ToList()
                    : null
            };
        }
    }
}