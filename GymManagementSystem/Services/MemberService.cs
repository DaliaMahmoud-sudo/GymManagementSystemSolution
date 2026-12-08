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
        private readonly IMembershipRepo _membershipRepo;

        public MemberService(IMemberRepo memberRepo, IMapper mapper, IMembershipRepo membershipRepo)
        {
            _memberRepo = memberRepo;
            _mapper = mapper;
            _membershipRepo = membershipRepo;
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


            try
            {
                var entity = _mapper.Map<Member>(member);
                var result = await _memberRepo.AddMemberAsync(entity, ct);
                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
           
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(
            CancellationToken ct)
        {
            var members = await _memberRepo.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<membersDetailsViewModel?> GetMemberByIdAsync(
            int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberWithUpcomingMembershipByIdAsync(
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

        public async Task<MemberUpdateViewModel?> GetMemberToUpdateAsync(
      int memberId, CancellationToken ct = default)
        {
            Member? member = await _memberRepo.FirstOrDefaultAsync(
                m => m.Id == memberId,ct: ct);

            Console.WriteLine($"Requested ID: {memberId}");
            Console.WriteLine($"Member found: {member != null}");

            if (member == null)
                return null;
   

          

            return _mapper.Map<MemberUpdateViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
           var member = await _memberRepo.FirstOrDefaultAsync(m => m.Id == memberId, true, ct);

            if (member == null)
            {
                return false;
            }
            var now = DateTime.Now;
            if(await _membershipRepo.AnyAsync(ms => ms.MemberId == memberId && ms.EndDate > now, ct))
            {
                return false;
            }
            var result = await _memberRepo.DeleteAsync(member, ct);
            return result > 0;
        }

        public async Task<bool> UpdateMemberAsync(int id, MemberUpdateViewModel member, CancellationToken ct = default)
        {
            var entity = await _memberRepo.FirstOrDefaultAsync(m => m.Id == id, true, ct);
            if (entity == null)
            {
                return false;
            }
            if(await _memberRepo.AnyAsync(m => m.Email == member.Email && m.Id != id, ct))
            {
                return false;
            }
            if (await _memberRepo.AnyAsync(m => m.Phone == member.PhoneNumber && m.Id != id, ct))
            {
                return false;
            }

            _mapper.Map(member, entity);
            var result = await _memberRepo.UpdateAsync(ct);
            return result > 0 ;
        }
    }
}