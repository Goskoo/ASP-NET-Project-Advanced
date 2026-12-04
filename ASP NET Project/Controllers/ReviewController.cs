using System.Security.Claims;
using ASP_NET_Project.Data.Constants;
using ASP_NET_Project.Services;
using ASP_NET_Project.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASP_NET_Project.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        private bool IsAdmin => User.IsInRole(RoleConstants.Administrator);

        [HttpPost]
        public async Task<IActionResult> Create(ReviewFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] = "Rating must be 1 to 5 and the comment at most 500 characters.";
            }
            else if (!await _reviewService.CreateAsync(UserId, model))
            {
                TempData["ReviewError"] = "You have already reviewed this mineral.";
            }

            return RedirectToAction("Details", "Mineral", new { id = model.MineralId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _reviewService.GetFormAsync(id, UserId, IsAdmin);
            if (model == null)
            {
                return NotFound();
            }

            ViewData["ReviewId"] = id;
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ReviewFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ReviewId"] = id;
                return View(model);
            }

            var updated = await _reviewService.EditAsync(id, UserId, IsAdmin, model);
            if (!updated)
            {
                return NotFound();
            }

            return RedirectToAction("Details", "Mineral", new { id = model.MineralId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int mineralId)
        {
            await _reviewService.DeleteAsync(id, UserId, IsAdmin);
            return RedirectToAction("Details", "Mineral", new { id = mineralId });
        }
    }
}