using ClinicManagement.Entities.Enum;

namespace ClinicManagement.Dtos.Doctor
{
    public class CreateDctorDto
    {
        public string Name { get; set; } = null!;
        public Title Title { get; set; }
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;

        public int YearsOfExperience { get; set; }
        public int CliniId { get; set; } 
    }
}
