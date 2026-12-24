using ClinicManagement.Dtos.Clinic;
using ClinicManagement.Entities;

namespace ClinicManagement.Services.Interface
{
    public interface IClinicServices
    {
        Task<IEnumerable<ClinicDto>> GetAllClinics(CancellationToken ct =default);
        Task<ClinicDto?> GetClinicById(int id, CancellationToken ct = default);
        Task<ClinicDto> CreateClinic(CreateClinicDto dto, CancellationToken ct = default);
        Task<bool> UpDateClinic(int id , UpdateClinicDto dto, CancellationToken ct = default);
        Task<bool> DeleteClinic(int id, CancellationToken ct = default);
        Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken cancellationToken = default);




    }
}
