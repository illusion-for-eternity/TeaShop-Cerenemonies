using DataModel.Entities;
using Repositories.Contracts;
using ServiceContracts;
using ServiceContracts.DTO.Tea;

namespace Services
{
    public class TeaService : ITeaService
    {
        private readonly ITeaRepository _teaRepository;

        private readonly IBrandRepository _brandRepository;

        public TeaService(ITeaRepository teaRepository, IBrandRepository brandRepository)
        {
            _teaRepository = teaRepository;
            _brandRepository = brandRepository;
        }

        public async Task<TeaResponse> AddTea(TeaRequest? teaRequest)
        {
            if (teaRequest == null)
            {
                throw new ArgumentNullException(nameof(teaRequest));
            }

            Brand? brand = await _brandRepository.GetEntity(teaRequest.BrandId);

            if (brand == null)
            {
                throw new ArgumentException("Brand is not found", nameof(teaRequest.BrandId));
            }

            Tea tea = teaRequest.ToTea();

            tea.Brand = brand;
            tea.BrandId = brand.BrandId;

            Tea teaFromAdd = await _teaRepository.AddEntity(tea);

            return teaFromAdd.ToTeaResponse();
        }

        public async Task<bool> DeleteTea(Guid guid)
        {
            Tea? tea = await _teaRepository.GetEntity(guid);

            if (tea == null)
            {
                return false;
            }

            await _teaRepository.DeleteEntity(tea);

            return true;
        }

        public async Task<List<TeaResponse>> GetAllTeas()
        {
            var teas = await _teaRepository.GetAllEntities();

            return teas.Select(tea => tea.ToTeaResponse()).ToList();
        }

        public async Task<TeaResponse?> GetTeaByIdAsync(Guid guid)
        {
            Tea? tea = await _teaRepository.GetEntity(guid);

            if (tea == null)
            {
                return null;
            }

            return tea.ToTeaResponse();
        }

        public async Task<TeaResponse> UpdateTeaAsync(Guid guid, TeaRequest? teaRequest)
        {
            if (teaRequest == null)
            {
                throw new ArgumentNullException(nameof(teaRequest));
            }

            Tea? tea = await _teaRepository.GetEntity(guid);

            if (tea == null)
            {
                throw new ArgumentException("No tea with such id exists", nameof(guid));
            }
            Brand? brand = await _brandRepository.GetEntity(teaRequest.BrandId);

            if (brand == null)
            {
                throw new ArgumentException("Brand is not found", nameof(teaRequest.BrandId));
            }

            tea.Name = teaRequest.Name;
            tea.Type = teaRequest.Type;
            tea.Origin = teaRequest.Origin;
            tea.SizeInGrams = teaRequest.SizeInGrams;
            tea.HealthBenefit = teaRequest.HealthBenefit;
            tea.Ingridients = teaRequest.Ingridients;
            tea.Price = teaRequest.Price;
            tea.Brand = brand;
            tea.BrandId = brand.BrandId;

            Tea updatedTea = await _teaRepository.UpdateEntity(tea);

            return updatedTea.ToTeaResponse();
        }
    }
}