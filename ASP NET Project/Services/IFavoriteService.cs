using ASP_NET_Project.Data.Models;

namespace ASP_NET_Project.Services
{
    public interface IFavoriteService
    {
        Task<IEnumerable<Mineral>> GetUserFavoritesAsync(string userId);
        Task<bool> IsFavoriteAsync(int mineralId, string userId);
        Task<bool> AddAsync(int mineralId, string userId);
        Task<bool> RemoveAsync(int mineralId, string userId);
    }
}