using ClinicManagement.Context;
using ClinicManagement.Entities;
using ClinicManagement.Repositroy.Interface;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repositroy.Class
{
    public class DoctorRepository(ClinicDbContext dbContext) : GenericRepositroy<Doctor,int> (dbContext)  ,IDoctorRepository
    {
    

        public async Task<IEnumerable<Doctor>> GetAllDoctorsWithClinicAsync(CancellationToken ct =default)
        {
          return  await dbContext.doctors.Include(d => d.Clinic).AsNoTracking().ToListAsync(ct);

        }
        public async Task<Doctor?> GetDoctorbyIdWithClinicIdAsync(int id,CancellationToken ct = default)
        {
            return await dbContext.doctors.Include(d => d.Clinic).AsNoTracking().FirstOrDefaultAsync(d=>d.Id==id,ct);

        }
        
    }
}
