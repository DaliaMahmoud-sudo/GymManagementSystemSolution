using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository.Interfaces
{
    public interface IMembershipRepo
    {
        Task <bool> AnyAsync(Expression<Func<Memberships, bool>> predicate, CancellationToken ct = default);
    }
}
