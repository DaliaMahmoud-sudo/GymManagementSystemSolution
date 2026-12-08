using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.Member;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {

        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberByIdAsync(id, ct);
            if (member == null)
            {
               TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(member);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( MemberCreateViewModel memberCreateViewModel , CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(memberCreateViewModel);
            
              var result=  await _memberService.CreateMemberAsync(memberCreateViewModel, ct);
            if (result == false)
            {
                ModelState.AddModelError("", "A Member cannot be created");
                return View(memberCreateViewModel);

            }
            TempData["Succes Message"] = "Member Created Successfully";


            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id, MemberUpdateViewModel memberUpdateViewModel, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(memberUpdateViewModel);

            var result = await _memberService.UpdateMemberAsync(id, memberUpdateViewModel, ct);
            if (result == false)
            {
                ModelState.AddModelError("", "A Member cannot be updated");
                return View(memberUpdateViewModel);
            }
            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberByIdAsync(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(member);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Member could not be deleted.";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Member deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
