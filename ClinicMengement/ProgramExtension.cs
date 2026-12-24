using ClinicManagement.Context;
using ClinicManagement.SeedData;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace ClinicManagement
{
    public static class ProgramExtension
    {

        public static async Task<WebApplication> MigrateDataSeed(this WebApplication app)
        {
            using var scop = app.Services.CreateAsyncScope();
            var DbContext = scop.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var FullPaht = Path.Combine(app.Environment.ContentRootPath, "Files");
            var Pindig = (await DbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (Pindig.Count() > 0)
            {
                await DbContext.Database.MigrateAsync();
            }

            await ClinicSeedData.SeedDataAsync(DbContext, FullPaht);
            return app;

        }
     
    }
}
