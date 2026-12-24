using AutoMapper;
using ClinicManagement.Dtos.Doctor;
using ClinicManagement.Entities;
using ClinicManagement.Repositroy.Class;
using ClinicManagement.Repositroy.Interface;
using ClinicManagement.Services.Interface;

namespace ClinicManagement.Services.Class
{
    public class DoctorServices(IDoctorRepository repositroy,IMapper mapper)  : IDoctorServices
    {

        public async Task<IEnumerable<DoctorsDto>> GetAll(CancellationToken ct = default)
        {
            var doctors= await repositroy.GetAllDoctorsWithClinicAsync(ct);

            return  mapper.Map<IEnumerable<DoctorsDto>>(doctors);

        }

        public async Task<DoctorsDto?> GetById(int id, CancellationToken ct = default)
        {
            var doctor = await repositroy.GetDoctorbyIdWithClinicIdAsync(id, ct);
            return mapper.Map<DoctorsDto>(doctor);

           
        }
        public async Task<DoctorsDto> Create(CreateDctorDto dto, CancellationToken ct = default)
        {
        var doctor= mapper.Map<Doctor>(dto);
           await repositroy.AddAsync(doctor, ct);
          return  mapper.Map<DoctorsDto>(doctor);


         }
        public async   Task<bool> UpDate(int id, UpdateDctorDto dto, CancellationToken ct = default)
        {
           var DoctorById = await repositroy.GetByIdAsync(id, ct);
            if (DoctorById is null) return false;

            mapper.Map(dto, DoctorById);
            DoctorById.UpdateAt = DateTime.Now;
          return await  repositroy.UpDateAsync(DoctorById) >0;
           
        }

        public async Task<bool> Delete(int id, CancellationToken ct = default)
        {
            var DoctorById = await repositroy.GetByIdAsync(id, ct);
            if (DoctorById is null) return false;
          return  await repositroy.DeleteAsync(DoctorById)>0;
        }

       
    }
}
