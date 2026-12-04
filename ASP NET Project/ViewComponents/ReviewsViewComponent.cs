using ASP_NET_Project.Services;
using ASP_NET_Project.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ASP_NET_Project.ViewComponents
{
    public class ReviewsViewComponent : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public ReviewsViewComponent(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IViewComponentResult> InvokeAsync(int mineralId)
        {
            var model = new MineralReviewsViewModel
            {
                MineralId = mineralId,
                AverageRating = await _reviewService.GetAverageRatingAsync(mineralId),
                Reviews = await _reviewService.GetByMineralAsync(mineralId),
                Form = new ReviewFormViewModel { MineralId = mineralId, Rating = 5 }
            };

            return View(model);
        }
    }
}