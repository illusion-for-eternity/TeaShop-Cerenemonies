using ServiceContracts.DTO;
using ServiceContracts.DTO.Brand;

namespace ServiceContracts
{
    public interface IBrandService
    {
        List<BrandResponse> GetAllBrands();

        BrandResponse? GetBrandById(Guid id);

        BrandResponse AddBrand(BrandRequest request);

        BrandResponse UpdateBrand(Guid id, BrandRequest request);

        bool DeleteBrand(Guid id);
    }
}