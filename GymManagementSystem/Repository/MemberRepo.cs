using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository
{
    public class MemberRepo : IMemberRepo
    {
        public readonly GymDBContext _context;
        public MemberRepo(GymDBContext context)
        {
            _context = context;
        }

        public async Task<int> AddMemberAsync(Member member, CancellationToken ct = default)
        {
            _context.Members.Add(member);
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.Members.AsNoTracking().AnyAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
           return await _context.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetMemberByIdAsync(int id, DateTime now, CancellationToken ct = default)
        {
            return await _context.Members.AsNoTracking().Include(m => m.MembershipSubscriptions
                                                        .Where(ms=>ms.EndDate > now)
                                                        .OrderBy(ms=> ms.StartDate)
                                                        .Take(1))
                                                        .ThenInclude(ms => ms.Plan)
                                                        .FirstOrDefaultAsync(m=>m.Id == id);
        }
    }
}
