using ClinicManagement.Dtos.Clinic;
using ClinicManagement.Dtos.Doctor;
using ClinicManagement.Entities;
using ClinicManagement.Repositroy.Interface;

namespace ClinicManagement.Services.Interface
{
    public interface IDoctorServices
    {
        Task<IEnumerable<DoctorsDto>> GetAll(CancellationToken ct = default);
        Task<DoctorsDto?> GetById(int id, CancellationToken ct = default);
        Task<DoctorsDto> Create(CreateDctorDto dto, CancellationToken ct = default);
        Task<bool> UpDate(int id, UpdateDctorDto dto, CancellationToken ct = default);
        Task<bool> Delete(int id, CancellationToken ct = default);


    }
}
