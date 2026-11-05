using ServiceContracts.DTO;
using ServiceContracts.DTO.Brand;

namespace ServiceContracts
{
    public interface IBrandService
    {
        Task<List<BrandResponse>> GetAllBrands();

        Task<BrandResponse?> GetBrandByIdAsync(Guid guid);

        Task<BrandResponse> AddBrand(BrandRequest? brandRequest);

        Task<BrandResponse> UpdateBrandAsync(Guid id, BrandRequest brandRequest);

        Task<bool> DeleteBrand(Guid guid);
    }
}