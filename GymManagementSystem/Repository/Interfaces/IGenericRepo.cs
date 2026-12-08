using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository.Interfaces
{
    public interface IGenericRepo<TEntity>   where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(int id,  CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);

        Task<int> AddMemberAsync(TEntity entity, CancellationToken ct = default);

        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool trackChanges = false, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);


        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
    }
}
