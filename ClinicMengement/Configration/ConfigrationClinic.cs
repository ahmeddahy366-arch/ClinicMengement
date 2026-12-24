using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Configration
{
    public class ConfigrationClinic : IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
            builder.Property(c => c.Specialty).HasMaxLength(100).IsRequired();
            builder.Property(c => c.Location).HasMaxLength(200).IsRequired();
            builder.Property(c => c.Phone).HasMaxLength(20).IsRequired();




            builder.HasIndex(c => c.Name).IsUnique();
        }
    }
}
