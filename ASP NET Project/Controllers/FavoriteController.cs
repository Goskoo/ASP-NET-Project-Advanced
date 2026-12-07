using System.Security.Claims;
using ASP_NET_Project.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASP_NET_Project.Controllers
{
    [Authorize]
    public class FavoriteController : Controller
    {
        private readonly IFavoriteService _favoriteService;

        public FavoriteController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        private bool TryGetUserId(out string userId)
        {
            userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            return !string.IsNullOrEmpty(userId);
        }

        public async Task<IActionResult> Index()
        {
            if (!TryGetUserId(out var userId))
            {
                return Challenge();
            }

            var minerals = await _favoriteService.GetUserFavoritesAsync(userId);
            return View(minerals);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int mineralId, string? returnUrl)
        {
            if (mineralId <= 0)
            {
                return NotFound();
            }

            if (!TryGetUserId(out var userId))
            {
                return Challenge();
            }

            await _favoriteService.AddAsync(mineralId, userId);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction("Details", "Mineral", new { id = mineralId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int mineralId, string? returnUrl)
        {
            if (mineralId <= 0)
            {
                return NotFound();
            }

            if (!TryGetUserId(out var userId))
            {
                return Challenge();
            }

            await _favoriteService.RemoveAsync(mineralId, userId);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}