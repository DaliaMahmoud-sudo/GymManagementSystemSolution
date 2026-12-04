using GymManagementSystem.ViewModel.plan;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int PlanId, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int PlanId, UpdatePlanViewModel planViewModel, CancellationToken ct = default);

    Task<bool> ToggleActivationPlanAsync(int PlanId, CancellationToken ct = default);

    }
}
