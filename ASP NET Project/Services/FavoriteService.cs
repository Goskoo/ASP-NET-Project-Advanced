using ASP_NET_Project.Data;
using ASP_NET_Project.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP_NET_Project.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly MineralApplicationDbContext _context;

        public FavoriteService(MineralApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsFavoriteAsync(int mineralId, string userId)
        {
            return await _context.Favorites
                .AnyAsync(f => f.MineralId == mineralId && f.UserId == userId);
        }

        public async Task<bool> AddAsync(int mineralId, string userId)
        {
            bool mineralExists = await _context.Minerals.AnyAsync(m => m.Id == mineralId);

            if (!mineralExists || await IsFavoriteAsync(mineralId, userId))
            {
                return false;
            }

            _context.Favorites.Add(new Favorite { MineralId = mineralId, UserId = userId });
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Mineral>> GetUserFavoritesAsync(string userId)
        {
            var favoriteIds = await _context.Favorites
                .Where(f => f.UserId == userId)
                .Select(f => f.MineralId)
                .ToListAsync();

            return await _context.Minerals
                .Where(m => favoriteIds.Contains(m.Id))
                .ToListAsync();
        }

        public async Task<bool> RemoveAsync(int mineralId, string userId)
        {
            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.MineralId == mineralId && f.UserId == userId);

            if (favorite == null)
            {
                return false;
            }

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}