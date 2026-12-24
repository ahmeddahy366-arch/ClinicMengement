using ClinicManagement.Entities;

namespace ClinicManagement.Repositroy.Interface
{
    public interface IDoctorRepository:IGenericRepositroy<Doctor,int>
    {
        public  Task<Doctor?> GetDoctorbyIdWithClinicIdAsync(int id, CancellationToken ct = default);
        public Task<IEnumerable<Doctor>> GetAllDoctorsWithClinicAsync(CancellationToken ct = default);




    }
}
