using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository;
using GymManagementSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

public class MemberRepo : GenericRepo<Member>, IMemberRepo
{
    private readonly GymDBContext _context;

    public MemberRepo(GymDBContext context) : base(context)
    {
        _context = context;
    }

    public async Task<Member?> GetMemberWithUpcomingMembershipByIdAsync(
        int id,
        DateTime now,
        CancellationToken ct = default)
    {
        return await _context.Members
            .AsNoTracking()
            .Include(m => m.MembershipSubscriptions
                .Where(ms => ms.EndDate > now)
                .OrderBy(ms => ms.StartDate)
                .Take(1))
            .ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
    }
}