using ASP_NET_Project.Data.Models;
using ASP_NET_Project.Services;
using ASP_NET_Project.ViewModels;
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace ASP_NET_Project.Tests
{
    public class ReviewServiceTests
    {
        [Fact]
        public async Task CreateAsync_ReturnsFalse_WhenDuplicateReviewForSameUserAndMineral()
        {
            using var context = TestDb.CreateContext();
            var mineral = await TestDb.AddMineralAsync(context);
            var service = new ReviewService(context);

            var form = new ReviewFormViewModel
            {
                MineralId = mineral.Id,
                Rating = 5,
                Comment = "Great specimen"
            };

            bool first = await service.CreateAsync("user-1", form);
            bool second = await service.CreateAsync("user-1", form);

            Assert.True(first);
            Assert.False(second);
            Assert.Equal(1, context.Reviews.Count(r => r.MineralId == mineral.Id && r.UserId == "user-1"));
        }

        [Fact]
        public async Task EditAsync_ByNonAuthor_ReturnsFalseAndDoesNotChangeReview()
        {
            using var context = TestDb.CreateContext();
            var mineral = await TestDb.AddMineralAsync(context);
            var review = new Review
            {
                MineralId = mineral.Id,
                UserId = "owner-1",
                Rating = 3,
                Comment = "Original comment"
            };
            context.Reviews.Add(review);
            await context.SaveChangesAsync();

            var service = new ReviewService(context);

            bool edited = await service.EditAsync(
                review.Id,
                "other-user",
                isAdmin: false,
                new ReviewFormViewModel
                {
                    MineralId = mineral.Id,
                    Rating = 1,
                    Comment = "Modified comment"
                });

            Assert.False(edited);
            var stored = await context.Reviews.FindAsync(review.Id);
            Assert.NotNull(stored);
            Assert.Equal(3, stored!.Rating);
            Assert.Equal("Original comment", stored.Comment);
        }

        [Fact]
        public async Task DeleteAsync_BlocksNonAuthorAndAllowsAdmin()
        {
            using var context = TestDb.CreateContext();
            var mineral = await TestDb.AddMineralAsync(context);
            var review = new Review
            {
                MineralId = mineral.Id,
                UserId = "owner-1",
                Rating = 4,
                Comment = "Review text"
            };
            context.Reviews.Add(review);
            await context.SaveChangesAsync();

            var service = new ReviewService(context);

            bool blocked = await service.DeleteAsync(review.Id, "other-user", isAdmin: false);
            Assert.False(blocked);
            Assert.Single(context.Reviews);

            bool deletedByAdmin = await service.DeleteAsync(review.Id, "admin-1", isAdmin: true);
            Assert.True(deletedByAdmin);
            Assert.Empty(context.Reviews);
        }

        [Fact]
        public async Task GetAverageRatingAsync_ReturnsNullWhenEmpty_AndCorrectAverageWithTwoReviews()
        {
            using var context = TestDb.CreateContext();
            var mineral = await TestDb.AddMineralAsync(context);
            var service = new ReviewService(context);

            Assert.Null(await service.GetAverageRatingAsync(mineral.Id));

            context.Reviews.AddRange(
                new Review { MineralId = mineral.Id, UserId = "user-1", Rating = 4, Comment = "Good" },
                new Review { MineralId = mineral.Id, UserId = "user-2", Rating = 5, Comment = "Excellent" }
            );
            await context.SaveChangesAsync();

            double? average = await service.GetAverageRatingAsync(mineral.Id);
            Assert.Equal(4.5, average);
        }

        [Fact]
        public async Task GetByMineralAsync_IncludesUser_WhenMatchingIdentityUserExists()
        {
            using var context = TestDb.CreateContext();
            var mineral = await TestDb.AddMineralAsync(context);
            var user = new IdentityUser
            {
                Id = "user-1",
                UserName = "collector@example.com",
                NormalizedUserName = "COLLECTOR@EXAMPLE.COM"
            };
            context.Users.Add(user);
            context.Reviews.Add(new Review
            {
                MineralId = mineral.Id,
                UserId = user.Id,
                Rating = 5,
                Comment = "Sharp crystal"
            });
            await context.SaveChangesAsync();

            var service = new ReviewService(context);
            var reviews = (await service.GetByMineralAsync(mineral.Id)).ToList();

            var item = Assert.Single(reviews);
            Assert.NotNull(item.User);
            Assert.Equal("collector@example.com", item.User.UserName);
        }

        [Fact]
        public async Task GetFormAsync_ReturnsNullForNonAuthor_AndFormForAuthorOrAdmin()
        {
            using var context = TestDb.CreateContext();
            var mineral = await TestDb.AddMineralAsync(context);
            var review = new Review { MineralId = mineral.Id, UserId = "author", Rating = 4, Comment = "Nice" };
            context.Reviews.Add(review);
            await context.SaveChangesAsync();
            var service = new ReviewService(context);

            Assert.Null(await service.GetFormAsync(review.Id, "someone-else", isAdmin: false));
            Assert.NotNull(await service.GetFormAsync(review.Id, "author", isAdmin: false));
            Assert.NotNull(await service.GetFormAsync(review.Id, "someone-else", isAdmin: true));
        }
    }
}