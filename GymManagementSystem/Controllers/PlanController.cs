using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository;
using GymManagementSystem.Repository.Interfaces;
using GymManagementSystem.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Matching;
using Microsoft.VisualBasic;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepo _planRepo;
        private readonly IMembershipRepo _membershipRepo;
        public PlanController(IPlanRepo planRepo, IMembershipRepo membershipRepo)
        {
            _planRepo = planRepo;
            _membershipRepo = membershipRepo;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await _planRepo.GetAllAsyncPlans();
            var planViewModels = plans.Select(p => new ViewModel.PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                DurationDays = p.DurationDays,
                Description = p.Description,
                IsActive = p.IsActive
            });
            return View(planViewModels);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            

            var plan = await _planRepo.GetPlanByIdAsync(id, cancellationToken);
            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan not found or is inactive.";
                return RedirectToAction("Index");

            }
            var hasActiveMemberships = await _membershipRepo.AnyAsync(m => m.PlanId == id, cancellationToken);
            if (hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "Cannot edit this plan as it has active memberships.";
                return RedirectToAction("Index");

            }
            var planViewModel = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description
            };

            return View(planViewModel);


        }

        
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatedPlan);

            var plan = await _planRepo.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan not found or is inactive.";
                return RedirectToAction("Index");

            }
            var hasActiveMemberships = await _membershipRepo.AnyAsync(m => m.PlanId == id, ct);
            if (hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "Cannot edit this plan as it has active memberships.";
                return RedirectToAction("Index");

            }

            plan.Description = updatedPlan.Description;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateOnly.FromDateTime(DateTime.UtcNow);

            var result = await _planRepo.UpdateAsync(ct)>0;
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan failed to update");
                return View(updatedPlan);
            }
            

        }
         


    }
}
