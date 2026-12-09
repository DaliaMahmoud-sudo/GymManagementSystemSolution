using GymManagementSystem.ViewModel.Membership;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetlAllMembershipsAsync(CancellationToken ct=default! );
    }
}
