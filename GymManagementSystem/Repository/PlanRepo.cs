using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Repository
{
    public class PlanRepo : IPlanRepo
    {
        private readonly GymDBContext _dBContext;

        public PlanRepo(GymDBContext dBContext)
        {
           _dBContext = dBContext;
        } 
        public async Task<IEnumerable<Plan>> GetAllAsyncPlans(CancellationToken ct = default)
        {
           
            return await _dBContext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dBContext.Plans.FindAsync(new object[] { id }, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await _dBContext.SaveChangesAsync(ct);
        }
    }
}
