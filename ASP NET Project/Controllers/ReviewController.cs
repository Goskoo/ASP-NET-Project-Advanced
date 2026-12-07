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

        private bool TryGetUserId(out string userId)
        {
            userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            return !string.IsNullOrEmpty(userId);
        }

        private bool IsAdmin => User.IsInRole(RoleConstants.Administrator);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReviewFormViewModel model)
        {
            if (model.MineralId <= 0)
            {
                return NotFound();
            }

            if (!TryGetUserId(out var userId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] = "Rating must be 1 to 5 and the comment at most 500 characters.";
            }
            else if (!await _reviewService.CreateAsync(userId, model))
            {
                TempData["ReviewError"] = "You have already reviewed this mineral.";
            }

            return RedirectToAction("Details", "Mineral", new { id = model.MineralId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            if (!TryGetUserId(out var userId))
            {
                return Challenge();
            }

            var model = await _reviewService.GetFormAsync(id, userId);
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
            if (id <= 0)
            {
                return NotFound();
            }

            if (!TryGetUserId(out var userId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                ViewData["ReviewId"] = id;
                return View(model);
            }

            var updated = await _reviewService.EditAsync(id, userId, model);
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
            if (id <= 0 || mineralId <= 0)
            {
                return NotFound();
            }

            if (!TryGetUserId(out var userId))
            {
                return Challenge();
            }

            await _reviewService.DeleteAsync(id, userId, IsAdmin);
            return RedirectToAction("Details", "Mineral", new { id = mineralId });
        }
    }
}