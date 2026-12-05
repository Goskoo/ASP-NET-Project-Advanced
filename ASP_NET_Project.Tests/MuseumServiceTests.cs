using ASP_NET_Project.Data.Models;
using ASP_NET_Project.Services;
using Xunit;

namespace ASP_NET_Project.Tests
{
    public class MuseumServiceTests
    {
        [Fact]
        public async Task GetDetailsAsync_ReturnsItemForValidId_AndNullForInvalidId()
        {
            using var context = TestDb.CreateContext();
            var museum = new Museum
            {
                Name = "Earth and Man",
                City = "Sofia",
                Country = "Bulgaria",
                Description = "Test museum"
            };
            context.Museums.Add(museum);
            await context.SaveChangesAsync();

            var service = new MuseumService(context);

            var found = await service.GetDetailsAsync(museum.Id);
            var missing = await service.GetDetailsAsync(9999);

            Assert.NotNull(found);
            Assert.Equal("Earth and Man", found!.Name);
            Assert.Null(missing);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAddedMuseums()
        {
            using var context = TestDb.CreateContext();
            context.Museums.AddRange(
                new Museum
                {
                    Name = "Earth and Man",
                    City = "Sofia",
                    Country = "Bulgaria",
                    Description = "Test museum"
                },
                new Museum
                {
                    Name = "Museum Two",
                    City = "Plovdiv",
                    Country = "Bulgaria",
                    Description = "Test museum"
                }
            );
            await context.SaveChangesAsync();

            var service = new MuseumService(context);
            var items = (await service.GetAllAsync()).ToList();

            Assert.Equal(2, items.Count);
            Assert.Contains(items, m => m.Name == "Earth and Man");
            Assert.Contains(items, m => m.Name == "Museum Two");
        }
    }
}