using GymManagementSystem.Entities;

namespace GymManagementSystem.Repository.Interfaces
{
    public interface IPlanRepo
    {
        Task<IEnumerable<Plan>> GetAllAsyncPlans(CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);
    }

}