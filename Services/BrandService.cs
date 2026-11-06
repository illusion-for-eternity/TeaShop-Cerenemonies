using AutoMapper;
using DataModel.Entities;
using Repositories.Contracts;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.DTO.Brand;
using ServiceContracts.DTO.Tea;

namespace Services
{
    public class BrandService : IBrandService
    {
        private readonly IMapper _mapper;

        private readonly ITeaRepository _teaRepository;

        private readonly IBrandRepository _brandRepository;

        public BrandService(IMapper mapper, ITeaRepository teaRepository, IBrandRepository brandRepository)
        {
            _mapper = mapper;
            _teaRepository = teaRepository;
            _brandRepository = brandRepository;
        }

        public async Task<BrandResponse> AddBrand(BrandRequest? brandRequest)
        {
            if (brandRequest == null)
            {
                throw new ArgumentNullException(nameof(brandRequest));
            }

            Brand brand = _mapper.Map<Brand>(brandRequest);
            brand.BrandId = Guid.NewGuid();
            brand.Name = brandRequest.Name;
            brand.Country = brandRequest.Country;
            brand.Founded = brandRequest.Founded;

            await _brandRepository.AddEntity(brand);

            return _mapper.Map<BrandResponse>(brand);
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
            return _mapper.Map<List<BrandResponse>>(brands.ToList());
        }

        public async Task<BrandResponse?> GetBrandByIdAsync(Guid guid)
        {
            Brand? brand = await _brandRepository.GetEntity(guid);
            if (brand == null)
            {
                return null;
            }
            return _mapper.Map<BrandResponse>(brand);
        }

        public async Task<List<TeaResponse>?> GetBrandTeas(Guid guid)
        {
            Brand? brand = await _brandRepository.GetEntity(guid);
            if (brand == null)
            {
                throw new ArgumentNullException(nameof(brand));
            }

            List<Tea>? teas = brand.Teas;

            return _mapper.Map<List<TeaResponse>>(teas);
        }

        public async Task<BrandResponse> UpdateBrandAsync(Guid guid, BrandRequest brandRequest)
        {
            Brand? brand = await _brandRepository.GetEntity(guid);

            if (brand == null)
            {
                throw new ArgumentNullException(nameof(brandRequest));
            }

            brand.Name = brandRequest.Name;
            brand.Country = brandRequest.Country;
            brand.Founded = brandRequest.Founded;

            await _brandRepository.UpdateEntity(brand);

            return _mapper.Map<BrandResponse>(brand);
        }
    }
}