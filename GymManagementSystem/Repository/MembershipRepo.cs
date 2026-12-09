using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository
{
    public class MembershipRepo : GenericRepo<Memberships>, IMembershipRepo
    {
        private readonly GymDBContext _dBContext;

        public MembershipRepo(GymDBContext dBContext) : base(dBContext)
        {
            _dBContext = dBContext;
        }

        public async Task<List<Memberships>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Memberships, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Memberships> query = _dBContext.Memberships.AsNoTracking()
                .Include(m => m.Member)
                .Include(m => m.Plan);
            if(predicate != null)
            {
                query = query.Where(predicate);
            }
            return await query.OrderBy(m => m.StartDate).ToListAsync(ct); 
        }
    }
}
