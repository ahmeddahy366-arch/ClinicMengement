using AutoMapper;
using ClinicManagement.Dtos.Clinic;
using ClinicManagement.Dtos.Doctor;
using ClinicManagement.Entities;

namespace ClinicManagement.Profiles
{
    public class MapperProfiles:Profile
    {
        public MapperProfiles()
        {
            Clinics();
            Doctors();


        }

        private void  Clinics()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>()
     .ForMember(dest => dest.Id, opt => opt.Ignore());

        }
        private void Doctors()
        {
            CreateMap<Doctor, DoctorsDto>()
                .ForMember(d => d.CliniName, d => d.MapFrom(d => d.Clinic.Name))
                .ForMember(d => d.Name, d => d.MapFrom(d => d.FullName));
            CreateMap<CreateDctorDto, Doctor>()
                 .ForMember(d => d.ClinicId, o => o.MapFrom(d => d.CliniId))
                  .ForMember(d => d.FullName, d => d.MapFrom(d => d.Name));
            CreateMap<UpdateDctorDto, Doctor>().ForMember(d => d.ClinicId, o => o.MapFrom(d => d.CliniId))
                .ForMember(d=>d.FullName,d=>d.MapFrom(d=>d.Name));


        }
    }
}
