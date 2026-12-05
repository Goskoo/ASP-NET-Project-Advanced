using ASP_NET_Project.Data.Models;
using ASP_NET_Project.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASP_NET_Project.Tests
{
    internal class MuseumServiceTests
    {
        [Fact]
        public async Task GetDetailsAsync_ReturnsItemForValidId_AndNullForInvalidId()
        {
            using var context = TestDb.CreateContext();
            var museum = new Museum { Name = "Earth and Man", City = "Sofia" };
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
                new Museum { Name = "Museum One", City = "City A" },
                new Museum { Name = "Museum Two", City = "City B" }
            );
            await context.SaveChangesAsync();

            var service = new MuseumService(context);
            var items = (await service.GetAllAsync()).ToList();

            Assert.Equal(2, items.Count);
            Assert.Contains(items, m => m.Name == "Museum One");
            Assert.Contains(items, m => m.Name == "Museum Two");
        }
    }
}
