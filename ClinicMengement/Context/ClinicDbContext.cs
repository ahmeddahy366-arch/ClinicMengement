using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Reflection;

namespace ClinicManagement.Context
{
    public class ClinicDbContext(DbContextOptions<ClinicDbContext> dbContext) : DbContext(dbContext)
    {

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Doctor> doctors { get; set; }

    }
}
