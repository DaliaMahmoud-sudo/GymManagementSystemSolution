using GymManagementSystem.ViewModel.Member;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        public Task<membersDetailsViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default);

        public Task<bool> CreateMemberAsync(MemberCreateViewModel member, CancellationToken ct = default);

        public Task<MemberUpdateViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default);
        public Task<bool> UpdateMemberAsync(int id,MemberUpdateViewModel member, CancellationToken ct = default);

        public Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default);

    }
}
