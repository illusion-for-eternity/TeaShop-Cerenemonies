using ServiceContracts.DTO;
using ServiceContracts.DTO.Tea;

namespace ServiceContracts
{
    public interface ITeaService
    {
        List<TeaResponse> GetAllTeas();

        TeaResponse? GetTeaById(Guid id);

        TeaResponse AddTea(TeaRequest? request);

        TeaResponse UpdateTea(Guid id, TeaRequest request);

        bool DeleteTea(Guid id);
    }
}