namespace ClinicManagement.Dtos.Clinic
{
    public class ClinicDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Specialty { get; set; } = default!;
        public string Location { get; set; } = default!;
        public string Phone { get; set; } = default!;
    }
}
