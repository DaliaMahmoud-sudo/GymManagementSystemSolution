using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository.Interfaces
{
    public interface IMemberRepo : IGenericRepo<Member>
    {
        Task<Member?> GetMemberWithUpcomingMembershipByIdAsync(int id, DateTime now, CancellationToken ct = default);

    }
}
