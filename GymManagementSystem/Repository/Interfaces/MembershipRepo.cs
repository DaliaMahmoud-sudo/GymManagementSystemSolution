using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository.Interfaces
{
    public class MembershipRepo : IMembershipRepo
    {
        private readonly GymDBContext _dBContext;

        public MembershipRepo(GymDBContext dBContext)
        {
            _dBContext = dBContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Memberships, bool>> predicate, CancellationToken ct = default)
        {
           return await _dBContext.Memberships.AnyAsync(predicate, ct);
        }
    }
}
