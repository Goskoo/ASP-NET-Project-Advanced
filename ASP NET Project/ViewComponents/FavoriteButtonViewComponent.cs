using System.Security.Claims;
using ASP_NET_Project.Services;
using ASP_NET_Project.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ASP_NET_Project.ViewComponents
{
    public class FavoriteButtonViewComponent : ViewComponent
    {
        private readonly IFavoriteService _favoriteService;

        public FavoriteButtonViewComponent(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int mineralId)
        {
            string? userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);

            var model = new FavoriteButtonViewModel
            {
                MineralId = mineralId,
                IsFavorite = userId != null && await _favoriteService.IsFavoriteAsync(mineralId, userId)
            };

            return View(model);
        }
    }
}