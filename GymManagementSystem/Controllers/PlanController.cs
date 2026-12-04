using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository;
using GymManagementSystem.Repository.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Matching;
using Microsoft.VisualBasic;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepo _planRepo;
        private readonly IMembershipRepo _membershipRepo;
        private readonly IPlanService _planService;
        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken ct) 
        {

            var planViewModels = await _planService.GetAllPlansAsync(ct); 
            return View(planViewModels);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            

            var plan = await _planService.GetPlanToUpdateAsync(id, cancellationToken);
            if(plan is null )
            {
                TempData["ErrorMessage"] = "Plan not found or is inactive.";
                return RedirectToAction("Index");

            }
      

            return View(plan);


        }

        
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatedPlan);



            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationPlanAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan state toggled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to toggle plan state.";
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
