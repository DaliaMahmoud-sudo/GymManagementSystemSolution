using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository.Interfaces
{
    public interface IMemberRepo
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberByIdAsync(int id, DateTime now, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default );

        Task<int> AddMemberAsync(Member member, CancellationToken ct = default);
    }
}
