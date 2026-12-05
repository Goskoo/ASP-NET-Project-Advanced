using ASP_NET_Project.Data.Models;
using ASP_NET_Project.Services;
using Xunit;

namespace ASP_NET_Project.Tests
{
    public class FavoriteServiceTests
    {
        [Fact]
        public async Task AddAsync_ReturnsFalse_WhenAlreadyFavorite()
        {
            using var context = TestDb.CreateContext();
            var mineral = await TestDb.AddMineralAsync(context);
            var service = new FavoriteService(context);

            bool first = await service.AddAsync(mineral.Id, "user-1");
            bool second = await service.AddAsync(mineral.Id, "user-1");

            Assert.True(first);
            Assert.False(second);
            Assert.Equal(1, context.Favorites.Count(f => f.UserId == "user-1"));
        }

        [Fact]
        public async Task RemoveAsync_OnlyRemovesTheCurrentUsersFavorite()
        {
            using var context = TestDb.CreateContext();
            var mineral = await TestDb.AddMineralAsync(context);
            context.Favorites.Add(new Favorite { MineralId = mineral.Id, UserId = "user-1" });
            context.Favorites.Add(new Favorite { MineralId = mineral.Id, UserId = "user-2" });
            await context.SaveChangesAsync();
            var service = new FavoriteService(context);

            bool removed = await service.RemoveAsync(mineral.Id, "user-1");

            Assert.True(removed);
            Assert.False(context.Favorites.Any(f => f.UserId == "user-1"));
            Assert.True(context.Favorites.Any(f => f.UserId == "user-2"));
        }

        [Fact]
        public async Task GetUserFavoritesAsync_DoesNotReturnOtherUsersFavorites()
        {
            using var context = TestDb.CreateContext();
            var mine = await TestDb.AddMineralAsync(context, "Topaz");
            var theirs = await TestDb.AddMineralAsync(context, "Garnet");
            context.Favorites.Add(new Favorite { MineralId = mine.Id, UserId = "user-1" });
            context.Favorites.Add(new Favorite { MineralId = theirs.Id, UserId = "user-2" });
            await context.SaveChangesAsync();
            var service = new FavoriteService(context);

            var result = (await service.GetUserFavoritesAsync("user-1")).ToList();

            Assert.Contains(result, m => m.Name == "Topaz");
            Assert.DoesNotContain(result, m => m.Name == "Garnet");
        }

        [Fact]
        public async Task AddAsync_ReturnsFalse_WhenMineralDoesNotExist()
        {
            using var context = TestDb.CreateContext();
            var service = new FavoriteService(context);

            bool added = await service.AddAsync(9999, "user-1");

            Assert.False(added);
            Assert.Empty(context.Favorites);
        }

        [Fact]
        public async Task IsFavoriteAsync_ReflectsWhichUserAddedTheMineral()
        {
            using var context = TestDb.CreateContext();
            var mineral = await TestDb.AddMineralAsync(context);
            var service = new FavoriteService(context);

            Assert.False(await service.IsFavoriteAsync(mineral.Id, "user-1"));

            await service.AddAsync(mineral.Id, "user-1");

            Assert.True(await service.IsFavoriteAsync(mineral.Id, "user-1"));
            Assert.False(await service.IsFavoriteAsync(mineral.Id, "user-2"));
        }
    }
}