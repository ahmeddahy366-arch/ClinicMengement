using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Configration
{
    public class ConfigrationDoctor : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(d => d.FullName).HasMaxLength(100).IsRequired();
            builder.Property(d => d.Email).HasMaxLength(100).IsRequired();
            builder.Property(d => d.Title).HasConversion<string>().HasColumnType("VarChar(20)");
            builder.HasOne(c => c.Clinic).WithMany(d => d.doctors).HasForeignKey(c=> c.ClinicId).OnDelete(DeleteBehavior.Restrict);


            builder.Property(d => d.Phone).HasMaxLength(20).IsRequired();
            builder.HasIndex(d => d.Phone).IsUnique();
            builder.HasIndex(d => d.Email).IsUnique();


        }
    }
}
