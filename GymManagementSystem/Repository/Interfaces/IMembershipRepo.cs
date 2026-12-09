using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository.Interfaces
{
    public interface IMembershipRepo : IGenericRepo<Memberships>
    {
        Task<List<Memberships>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Memberships, bool>>? predicate=null, CancellationToken ct = default);
    }
}
