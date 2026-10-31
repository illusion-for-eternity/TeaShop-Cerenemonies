using ServiceContracts.DTO;
using ServiceContracts.DTO.Tea;

namespace ServiceContracts
{
    public interface ITeaService
    {
        List<TeaResponse> GetAllTeas();

        TeaResponse? GetTeaById(Guid guid);

        TeaResponse AddTea(TeaRequest? teaRequest);

        TeaResponse UpdateTea(Guid id, TeaRequest teaRequest);

        bool DeleteTea(Guid guid);
    }
}