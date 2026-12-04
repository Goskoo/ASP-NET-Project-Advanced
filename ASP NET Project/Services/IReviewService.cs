using ASP_NET_Project.Data.Models;
using ASP_NET_Project.ViewModels;

namespace ASP_NET_Project.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<Review>> GetByMineralAsync(int mineralId);
        Task<double?> GetAverageRatingAsync(int mineralId);
        Task<ReviewFormViewModel?> GetFormAsync(int reviewId, string userId, bool isAdmin);
        Task<bool> CreateAsync(string userId, ReviewFormViewModel model);
        Task<bool> EditAsync(int reviewId, string userId, bool isAdmin, ReviewFormViewModel model);
        Task<bool> DeleteAsync(int reviewId, string userId, bool isAdmin);
    }
}