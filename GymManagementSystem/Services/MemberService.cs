using AutoMapper;
using GymManagementSystem.Repository.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.Member;
using GymManagementSystem.Entities;

namespace GymManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepo _memberRepo;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepo memberRepo, IMapper mapper)
        {
            _memberRepo = memberRepo;
            _mapper = mapper;
        }

        public async Task<bool> CreateMemberAsync(MemberCreateViewModel member, CancellationToken ct = default)
        {
           var isOldEnough = DateTime.Now.Year - member.DateOfBirth.Year >= 16;
            if (!isOldEnough)
            {
                return false;
            }   
            if(await _memberRepo.AnyAsync(m => m.Email == member.Email, ct))
            {
                return false;
            }
            if(await _memberRepo.AnyAsync(m => m.Phone == member.PhoneNumber, ct))
            {
                return false;
            }


            var entity = _mapper.Map<Member>(member);
            var result = await _memberRepo.AddMemberAsync(entity, ct);
            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct)
        {
            var members = await _memberRepo.GetAllMembersAsync(ct);

            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<membersDetailsViewModel?> GetMemberByIdAsync(
            int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberByIdAsync(
                id, DateTime.Now, ct);

            if (member == null)
                return null;

            var viewModel = _mapper.Map<membersDetailsViewModel>(member);

            var membership = member.MembershipSubscriptions
                .FirstOrDefault();

            viewModel.MembershipStatus = membership == null
                ? null
                : membership.StartDate <= DateTime.Now
                    ? "Active"
                    : "Upcoming";

            return viewModel;
        }
    }
}