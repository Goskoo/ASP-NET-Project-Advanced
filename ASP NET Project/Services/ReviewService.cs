using ASP_NET_Project.Data;
using ASP_NET_Project.Data.Models;
using ASP_NET_Project.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ASP_NET_Project.Services
{
    public class ReviewService : IReviewService
    {
        private readonly MineralApplicationDbContext _context;

        public ReviewService(MineralApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Review>> GetByMineralAsync(int mineralId)
        {
            return await _context.Reviews
                .AsNoTracking()
                .Include(r => r.User)
                .Where(r => r.MineralId == mineralId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<double?> GetAverageRatingAsync(int mineralId)
        {
            return await _context.Reviews
                .Where(r => r.MineralId == mineralId)
                .AverageAsync(r => (double?)r.Rating);
        }

        public async Task<ReviewFormViewModel?> GetFormAsync(int reviewId, string userId, bool isAdmin)
        {
            var review = await _context.Reviews.AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == reviewId);

            if (review == null || (review.UserId != userId && !isAdmin))
            {
                return null;
            }

            return new ReviewFormViewModel
            {
                MineralId = review.MineralId,
                Rating = review.Rating,
                Comment = review.Comment
            };
        }

        public async Task<bool> CreateAsync(string userId, ReviewFormViewModel model)
        {
            bool mineralExists = await _context.Minerals.AnyAsync(m => m.Id == model.MineralId);
            bool alreadyReviewed = await _context.Reviews
                .AnyAsync(r => r.MineralId == model.MineralId && r.UserId == userId);

            if (!mineralExists || alreadyReviewed)
            {
                return false;
            }

            _context.Reviews.Add(new Review
            {
                MineralId = model.MineralId,
                UserId = userId,
                Rating = model.Rating,
                Comment = model.Comment
            });

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EditAsync(int reviewId, string userId, bool isAdmin, ReviewFormViewModel model)
        {
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId);
            if (review == null || (review.UserId != userId && !isAdmin))
            {
                return false;
            }
            review.Rating = model.Rating;
            review.Comment = model.Comment;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int reviewId, string userId, bool isAdmin)
        {
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId);
            if (review != null && (review.UserId == userId || isAdmin))
            {
                _context.Reviews.Remove(review);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}