using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using DataModel.Entities;
using Repositories.Contracts;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.DTO.Tea;

namespace Services
{
    public class TeaService : ITeaService
    {
        private readonly IMapper _mapper;

        private readonly ITeaRepository _teaRepository;

        private readonly IBrandRepository _brandRepository;

        public TeaService(IMapper mapper, ITeaRepository teaRepository, IBrandRepository brandRepository)
        {
            _mapper = mapper;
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

            Tea tea = _mapper.Map<Tea>(teaRequest);
            if (brand != null)
            {
                tea.Brand = brand;
                tea.BrandId = brand.BrandId;
            }

            await _teaRepository.AddEntity(tea);

            return _mapper.Map<TeaResponse>(tea);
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
            var list = teas.ToList();
            return _mapper.Map<List<TeaResponse>>(list);
        }

        public async Task<TeaResponse?> GetTeaByIdAsync(Guid guid)
        {
            Tea? tea = await _teaRepository.GetEntity(guid);

            if (tea == null)
            {
                return null;
            }

            return _mapper.Map<TeaResponse>(tea);
        }

        public async Task<TeaResponse> UpdateTeaAsync(Guid guid, TeaRequest teaRequest)
        {
            Tea? tea = await _teaRepository.GetEntity(guid);

            if (tea == null)
            {
                throw new Exception("No tea with such id exists");
            }

            tea.Name = teaRequest.Name;
            tea.Type = teaRequest.Type;
            tea.Origin = teaRequest.Origin;
            tea.SizeInGrams = teaRequest.SizeInGrams;
            tea.HealthBenefit = teaRequest.HealthBenefit;
            tea.Ingridients = teaRequest.Ingridients;
            tea.Price = teaRequest.Price;

            Brand? brand = await _brandRepository.GetEntity(teaRequest.BrandId);
            if (brand != null)
            {
                tea.Brand = brand;
                tea.BrandId = brand.BrandId;
            }

            Tea? updatedTea = await _teaRepository.UpdateEntity(tea);

            return _mapper.Map<TeaResponse>(updatedTea);
        }
    }
}