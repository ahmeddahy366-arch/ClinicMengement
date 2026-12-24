using ClinicManagement.Entities;
using System.Linq.Expressions;

namespace ClinicManagement.Repositroy.Interface
{
    public interface IGenericRepositroy<Entity,Key> where Entity:BaseEntity<Key>
    {
        Task< IEnumerable< Entity>> GetAllAsync(CancellationToken ct = default);
        Task<Entity?> GetByIdAsync(Key id ,CancellationToken ct = default);
        Task<int> AddAsync(Entity entity, CancellationToken ct = default);
        Task<int> UpDateAsync(Entity entity, CancellationToken ct = default);
        Task<int> DeleteAsync(Entity entity, CancellationToken ct = default);
        Task<int> SaveAsync(CancellationToken ct = default);





    }
}
