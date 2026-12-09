using AutoMapper;
using GymManagementSystem.Repository.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.Membership;

namespace GymManagementSystem.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepo _membershipRepo;
        private readonly IMapper _mapper;

        public MembershipService( IMembershipRepo membershipRepo, IMapper mapper)
        {
            _membershipRepo = membershipRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetlAllMembershipsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var memberships = await _membershipRepo.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }
    }
}
