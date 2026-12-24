namespace ClinicManagement.Entities
{
    public class Clinic:BaseEntity<int>
    {
        
        public string Name { get; set; } = default!;
        public string Specialty { get; set; }= default!;
        public string Location { get; set; }= default!;
        public string Phone { get; set; }= default!;
        public bool IsActive { get; set; }
        public IEnumerable<Doctor> doctors { get; set; }    

    }
}
