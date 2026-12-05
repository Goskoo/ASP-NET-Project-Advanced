using ASP_NET_Project.Data.Models;
using ASP_NET_Project.Services;
using Xunit;

namespace ASP_NET_Project.Tests
{
    public class LocationServiceTests
    {
        [Fact]
        public async Task GetDetailsAsync_ReturnsItemForValidId_AndNullForInvalidId()
        {
            using var context = TestDb.CreateContext();
            var location = new Location { Name = "Rhodope Mine", Country = "Bulgaria" };
            context.Locations.Add(location);
            await context.SaveChangesAsync();

            var service = new LocationService(context);

            var found = await service.GetDetailsAsync(location.Id);
            var missing = await service.GetDetailsAsync(9999);

            Assert.NotNull(found);
            Assert.Equal("Rhodope Mine", found!.Name);
            Assert.Null(missing);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAddedLocations()
        {
            using var context = TestDb.CreateContext();
            context.Locations.AddRange(
                new Location { Name = "Location One", Country = "Country A" },
                new Location { Name = "Location Two", Country = "Country B" }
            );
            await context.SaveChangesAsync();

            var service = new LocationService(context);
            var items = (await service.GetAllAsync()).ToList();

            Assert.Equal(2, items.Count);
            Assert.Contains(items, l => l.Name == "Location One");
            Assert.Contains(items, l => l.Name == "Location Two");
        }
    }