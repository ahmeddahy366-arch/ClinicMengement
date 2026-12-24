using ClinicManagement.Context;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ClinicManagement.SeedData
{
    public static class ClinicSeedData
    {


        public async static Task SeedDataAsync(ClinicDbContext  clinicDbContext, string FolderPath)
        {
            try
            {

                if (!await clinicDbContext.Clinics.AnyAsync())
                {

                 var Clinics =   await LoadData<Clinic>("clinics.json", FolderPath);
                 
                          clinicDbContext.AddRange(Clinics);
                    if (clinicDbContext.ChangeTracker.HasChanges())
                    {
                       await clinicDbContext.SaveChangesAsync();
                        Console.WriteLine("SeedingClinic Successeded");
                    }


                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }
           

        }

        public static async Task<List<T>> LoadData<T>(string FileName,string FolderPath)
        {
            if (string.IsNullOrEmpty( FileName) ||string.IsNullOrEmpty( FolderPath) )return null;
         var fullPath =  Path.Combine(FolderPath,FileName);
            if (!File.Exists(fullPath)) return null;
         var JsonData = await File.ReadAllTextAsync(fullPath);
            var option = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return   JsonSerializer.Deserialize<List<T>>(JsonData, option) ?? [];

        }
        

    }
}
