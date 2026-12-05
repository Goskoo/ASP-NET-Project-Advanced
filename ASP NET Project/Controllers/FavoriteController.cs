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

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public async Task<IActionResult> Index()
        {
            var minerals = await _favoriteService.GetUserFavoritesAsync(UserId);
            return View(minerals);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int mineralId)
        {
            await _favoriteService.AddAsync(mineralId, UserId);
            return RedirectToAction("Details", "Mineral", new { id = mineralId });
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int mineralId)
        {
            await _favoriteService.RemoveAsync(mineralId, UserId);
            return RedirectToAction(nameof(Index));
        }
    }
}