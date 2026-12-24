using ClinicManagement.Entities;
using ClinicManagement.Entities.Enum;


namespace ClinicManagement.Dtos.Doctor
{
    public class DoctorsDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;

        public string Name { get; set; } = null!;
        public Title Title { get; set; }
        public int YearsOfExpreince { get; set; }
        public string CliniName { get; set; } = null!;
    }
}
