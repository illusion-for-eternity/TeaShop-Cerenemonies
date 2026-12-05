using DataModel.Entities;
using Repositories.Contracts;
using ServiceContracts;
using ServiceContracts.DTO.Brand;
using ServiceContracts.DTO.Tea;

namespace Services
{
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository _brandRepository;

        public BrandService(IBrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }

        public async Task<BrandResponse> AddBrand(BrandRequest? brandRequest)
        {
            if (brandRequest == null)
            {
                throw new ArgumentNullException(nameof(brandRequest));
            }

            Brand brand = brandRequest.ToBrand();
            brand.BrandId = Guid.NewGuid();

            Brand addedBrand = await _brandRepository.AddEntity(brand);

            return addedBrand.ToBrandResponse();
        }

        public async Task<bool> DeleteBrand(Guid guid)
        {
            Brand? brand = await _brandRepository.GetEntity(guid);

            if (brand == null)
            {
                return false;
            }

            await _brandRepository.DeleteEntity(brand);

            return true;
        }

        public async Task<List<BrandResponse>> GetAllBrands()
        {
            var brands = await _brandRepository.GetAllEntities();

            return brands.Select(brand => brand.ToBrandResponse()).ToList();
        }

        public async Task<BrandResponse?> GetBrandByIdAsync(Guid guid)
        {
            Brand? brand = await _brandRepository.GetEntity(guid);

            if (brand == null)
            {
                return null;
            }

            return brand.ToBrandResponse(includeTeas: true);
        }

        public async Task<List<TeaResponse>?> GetBrandTeas(Guid guid)
        {
            Brand? brand = await _brandRepository.GetEntity(guid);

            if (brand == null)
            {
                throw new ArgumentException("No brand with such id exists", nameof(guid));
            }

            return brand.Teas?.Select(tea => tea.ToTeaResponse()).ToList() ?? new List<TeaResponse>();
        }

        public async Task<BrandResponse> UpdateBrandAsync(Guid guid, BrandRequest? brandRequest)
        {
            if (brandRequest == null)
            {
                throw new ArgumentNullException(nameof(brandRequest));
            }

            Brand? brand = await _brandRepository.GetEntity(guid);

            if (brand == null)
            {
                throw new ArgumentException("No brand with such id exists", nameof(guid));
            }

            brand.Name = brandRequest.Name;
            brand.Country = brandRequest.Country;
            brand.Founded = brandRequest.Founded;

            Brand updatedBrand = await _brandRepository.UpdateEntity(brand);

            return updatedBrand.ToBrandResponse();
        }
    }
}