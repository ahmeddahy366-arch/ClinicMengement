namespace ClinicManagement.Entities
{
    public class BaseEntity<key>
    {
        public key Id { get; set; } = default!;
        public DateTime CreatAt { get; set; } = DateTime.Now;
        public DateTime? UpdateAt { get; set; } 

    }
}
