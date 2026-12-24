using AutoMapper;
using ClinicManagement.Dtos.Clinic;
using ClinicManagement.Entities;
using ClinicManagement.Repositroy.Interface;
using ClinicManagement.Services.Interface;

namespace ClinicManagement.Services.Class
{
    public class ClinicServices(IGenericRepositroy<Clinic,int> repositry,IMapper mapper) : IClinicServices
    {
        public async Task<IEnumerable<ClinicDto>> GetAllClinics(CancellationToken ct = default)
        {
           var clinics= await repositry.GetAllAsync(ct);
          return  mapper.Map<IEnumerable<ClinicDto>>(clinics);

        }
        public async Task<ClinicDto?> GetClinicById(int id, CancellationToken ct = default)
        {
       var clinic=   await  repositry.GetByIdAsync(id, ct);
            if (clinic is null) return null;

            return mapper.Map<ClinicDto>(clinic);
        }
        public async Task<ClinicDto> CreateClinic(CreateClinicDto dto , CancellationToken ct = default)
        {
            var Clinic = mapper.Map<Clinic>(dto);
             await repositry.AddAsync(Clinic, ct);
            return mapper.Map<ClinicDto>(Clinic);
        }


        public async Task<bool> UpDateClinic(int id, UpdateClinicDto dto , CancellationToken ct = default)
        {
            var clinicById = await repositry.GetByIdAsync(id, ct);
            if (clinicById is null) return false;
            mapper.Map(dto, clinicById);
            clinicById.UpdateAt = DateTime.UtcNow;
           return  await repositry.UpDateAsync(clinicById, ct)>0;
      


        }


        public async Task<bool> DeleteClinic(int id, CancellationToken ct = default)
        {
          var clinic= await repositry.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            return await repositry.DeleteAsync(clinic)>0;

        }
        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
          var clinic = await repositry.GetByIdAsync(id,ct );
            if (clinic is null) return false;

            clinic.IsActive = dto.IsActive;
            clinic.UpdateAt = DateTime.UtcNow;
           return await repositry.UpDateAsync(clinic)>0;


        }


      
    }
}
