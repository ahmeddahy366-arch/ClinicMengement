using ClinicManagement.Context;
using ClinicManagement.Entities;
using ClinicManagement.Repositroy.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq.Expressions;

namespace ClinicManagement.Repositroy.Class
{
    public class GenericRepositroy<Entity,Key>(ClinicDbContext dbContext) : IGenericRepositroy<Entity, Key> where Entity : BaseEntity<Key>
    {
        
        public async Task<IEnumerable<Entity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<Entity>().AsNoTracking().ToListAsync(ct);
        }
        public async Task<Entity?> GetByIdAsync(Key id, CancellationToken ct = default)
        {
            return await dbContext.Set<Entity>().FindAsync(id, ct);
        }

        public async Task<int> AddAsync(Entity entity, CancellationToken ct = default)
        {
            await  dbContext.Set<Entity>().AddAsync(entity, ct);
            return  await SaveAsync(ct);


        }
        public async Task<int> UpDateAsync(Entity entity, CancellationToken ct = default)
        {
             dbContext.Update(entity);
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(Entity entity, CancellationToken ct = default)
        {
            dbContext.Remove(entity);
            return await SaveAsync(ct);
        }

       

      
        public async Task<int> SaveAsync( CancellationToken ct =default)
        {
            try
            {
              return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine( ex.Message);

                return 0;
            }
        }
        
    }
}
