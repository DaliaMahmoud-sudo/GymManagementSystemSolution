using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository
{
    public class GenericRepo<TEntity> : IGenericRepo<TEntity> where TEntity : BaseEntity
    {
        protected readonly GymDBContext _context;
        protected readonly DbSet<TEntity> _dbSet;

        public GenericRepo(GymDBContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }
        private async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex)
            {
                // Handle database update exceptions
                throw new Exception("An error occurred while updating the database.", ex);
            }
            catch (Exception ex)
            {
                // Handle other exceptions
                throw new Exception("An unexpected error occurred.", ex);
            }
        }
        public async Task<int> AddMemberAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbSet.Add(entity);
            return await SaveChangesAsync(ct);

        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbSet.AnyAsync(predicate, ct);

        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbSet.Remove(entity);
            return await SaveChangesAsync(ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool trackChanges = false, CancellationToken ct = default)
        {
           IQueryable<TEntity> query = _dbSet;
            if (!trackChanges)
            {
                query = query.AsNoTracking();
            }
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
                return await _dbSet.AsNoTracking().ToListAsync(ct);

        }

        public async  Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbSet.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveChangesAsync(ct);
        }
    }
}
