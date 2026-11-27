using GymManagementSystem.Contexts;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private GymDBContext dbcontext= new GymDBContext();
        public async Task<IActionResult> Index()
        {
            var plans =  dbcontext.Plans.ToList();
            return View(plans);
        }
    }
}
