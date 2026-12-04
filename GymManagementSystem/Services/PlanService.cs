
using GymManagementSystem.Repository.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.plan;

namespace GymManagementSystem.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepo _planRepo;
        private readonly IMembershipRepo _membershipRepo;

        public PlanService(IPlanRepo planRepo, IMembershipRepo membershipRepo)
        {
            _planRepo = planRepo;
            _membershipRepo = membershipRepo;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(
            CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllAsyncPlans(ct);

            return plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                DurationDays = p.DurationDays,
                Description = p.Description,
                IsActive = p.IsActive
            });
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(
            int PlanId, CancellationToken ct = default)
        {

            var plan = await _planRepo.GetPlanByIdAsync(PlanId, ct);
            if (plan is null || !plan.IsActive)
            return null;
 ;
            if (await HasCurrentMembership(PlanId, ct))
                return null;
           return new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description
            };

        }
        private async Task<bool>  HasCurrentMembership(
            int planId, CancellationToken ct = default)
        {
            return await _membershipRepo.AnyAsync(m => m.PlanId == planId, ct);
        }

        public async Task<bool> UpdatePlanAsync(
            int PlanId, UpdatePlanViewModel model,CancellationToken ct = default)
        {
            

            var plan = await _planRepo.GetPlanByIdAsync(PlanId, ct);
            if (plan is null || !plan.IsActive)
                return false;

            if (await HasCurrentMembership(PlanId, ct))
            {

                return false;
            }

            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);

             return await _planRepo.UpdateAsync(ct) > 0;
          

        }

        public async Task<bool> ToggleActivationPlanAsync(int PlanId, CancellationToken ct = default)
        {
           var plan= await _planRepo.GetPlanByIdAsync(PlanId, ct);
            if (plan is null || (plan.IsActive && await HasCurrentMembership(PlanId, ct)))
                return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);
            return await _planRepo.UpdateAsync(ct) > 0;
        }
    }
}
