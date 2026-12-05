using ServiceContracts.DTO;
using ServiceContracts.DTO.Tea;

namespace ServiceContracts
{
    public interface ITeaService
    {
        Task<List<TeaResponse>> GetAllTeas();

        Task<TeaResponse?> GetTeaByIdAsync(Guid guid);

        Task<TeaResponse> AddTea(TeaRequest? teaRequest);

        Task<TeaResponse> UpdateTeaAsync(Guid id, TeaRequest? teaRequest);

        Task<bool> DeleteTea(Guid guid);
    }
}