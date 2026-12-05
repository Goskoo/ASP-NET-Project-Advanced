using ASP_NET_Project.Data.Enum;
using ASP_NET_Project.Data.Models;
using ASP_NET_Project.Services;
using ASP_NET_Project.ViewModels;
using Xunit;

namespace ASP_NET_Project.Tests
{
    public class MineralServiceTests
    {
        [Fact]
        public async Task GetListAsync_FiltersByName()
        {
            using var context = TestDb.CreateContext();
            await TestDb.AddMineralAsync(context, "Amethyst");
            await TestDb.AddMineralAsync(context, "Calcite");
            var service = new MineralService(context);

            var result = await service.GetListAsync(
                new MineralQueryModel { SearchTerm = "Amethyst" }, pageSize: 10);

            Assert.Contains(result.Minerals, m => m.Name == "Amethyst");
            Assert.DoesNotContain(result.Minerals, m => m.Name == "Calcite");
        }

        [Fact]
        public async Task GetListAsync_FiltersByColor()
        {
            using var context = TestDb.CreateContext();
            var emerald = await TestDb.AddMineralAsync(context, "Emerald");
            emerald.Colors = "Green";
            var ruby = await TestDb.AddMineralAsync(context, "Ruby");
            ruby.Colors = "Red";
            await context.SaveChangesAsync();

            var service = new MineralService(context);

            var result = await service.GetListAsync(
                new MineralQueryModel { SearchTerm = "Green" }, pageSize: 10);

            Assert.Contains(result.Minerals, m => m.Name == "Emerald");
            Assert.DoesNotContain(result.Minerals, m => m.Name == "Ruby");
        }

        [Fact]
        public async Task GetListAsync_FiltersByLocation()
        {
            using var context = TestDb.CreateContext();
            var location = new Location { Country = "Russia", RegionName = "Kola Peninsula" };
            context.Locations.Add(location);

            var matching = await TestDb.AddMineralAsync(context, "Eudialyte");
            matching.Locations.Add(location);

            await TestDb.AddMineralAsync(context, "Quartz");
            await context.SaveChangesAsync();

            var service = new MineralService(context);

            var result = await service.GetListAsync(
                new MineralQueryModel { LocationId = location.Id }, pageSize: 10);

            Assert.Contains(result.Minerals, m => m.Name == "Eudialyte");
            Assert.DoesNotContain(result.Minerals, m => m.Name == "Quartz");
        }

        [Fact]
        public async Task GetListAsync_FiltersByMuseum()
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

            var matching = await TestDb.AddMineralAsync(context, "Fluorite");
            matching.Museums.Add(museum);

            await TestDb.AddMineralAsync(context, "Gypsum");
            await context.SaveChangesAsync();

            var service = new MineralService(context);

            var result = await service.GetListAsync(
                new MineralQueryModel { MuseumId = museum.Id }, pageSize: 10);

            Assert.Contains(result.Minerals, m => m.Name == "Fluorite");
            Assert.DoesNotContain(result.Minerals, m => m.Name == "Gypsum");
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenIdDoesNotExist()
        {
            using var context = TestDb.CreateContext();
            var service = new MineralService(context);

            var result = await service.GetByIdAsync(9999);

            Assert.Null(result);
        }

        [Fact]
        public async Task CreateAsync_AttachesSelectedLocations()
        {
            using var context = TestDb.CreateContext();
            var loc1 = new Location { Country = "Bulgaria", RegionName = "Site A" };
            var loc2 = new Location { Country = "Bulgaria", RegionName = "Site B" };
            context.Locations.AddRange(loc1, loc2);
            await context.SaveChangesAsync();

            var service = new MineralService(context);
            var model = new MineralFormViewModel
            {
                Name = "Spinel",
                Category = MineralCategory.Oxide,
                Colors = "Red",
                Luster = "Vitreous",
                MohsScale = "8",
                SelectedLocationIds = new List<int> { loc1.Id, loc2.Id }
            };

            await service.CreateAsync(model);

            var created = context.Minerals.FirstOrDefault(m => m.Name == "Spinel");
            Assert.NotNull(created);
            Assert.Equal(2, created!.Locations.Count);
        }

        [Fact]
        public async Task EditAsync_ReturnsFalseForMissingId_AndReplacesLocationLinks()
        {
            using var context = TestDb.CreateContext();
            var loc1 = new Location { Country = "Peru", RegionName = "Old Site" };
            var loc2 = new Location { Country = "Peru", RegionName = "New Site" };
            context.Locations.AddRange(loc1, loc2);

            var mineral = await TestDb.AddMineralAsync(context, "Pyrite");
            mineral.Locations.Add(loc1);
            await context.SaveChangesAsync();

            var service = new MineralService(context);

            bool missingResult = await service.EditAsync(9999, new MineralFormViewModel
            {
                Name = "Missing",
                Category = MineralCategory.Sulfide,
                Colors = "Brass",
                Luster = "Metallic",
                MohsScale = "6.5"
            });
            Assert.False(missingResult);

            bool edited = await service.EditAsync(mineral.Id, new MineralFormViewModel
            {
                Name = "Pyrite Updated",
                Category = MineralCategory.Sulfide,
                Colors = "Brass",
                Luster = "Metallic",
                MohsScale = "6.5",
                SelectedLocationIds = new List<int> { loc2.Id }
            });

            Assert.True(edited);
            var updated = await service.GetByIdAsync(mineral.Id);
            Assert.NotNull(updated);
            Assert.Equal("Pyrite Updated", updated!.Name);
            Assert.Single(updated.Locations);
            Assert.Equal(loc2.Id, updated.Locations.First().Id);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsTrueFirstTime_AndFalseSecondTime()
        {
            using var context = TestDb.CreateContext();
            var mineral = await TestDb.AddMineralAsync(context, "Talc");
            var service = new MineralService(context);

            bool firstDelete = await service.DeleteAsync(mineral.Id);
            bool secondDelete = await service.DeleteAsync(mineral.Id);

            Assert.True(firstDelete);
            Assert.False(secondDelete);
            Assert.Null(await service.GetByIdAsync(mineral.Id));
        }

        [Fact]
        public async Task GetFormByIdAsync_ReturnsNullWhenMissing_AndSelectedIdsWhenFound()
        {
            using var context = TestDb.CreateContext();
            var location = new Location { Country = "Peru", RegionName = "Huanzala" };
            context.Locations.Add(location);
            var mineral = await TestDb.AddMineralAsync(context, "Galena");
            mineral.Locations.Add(location);
            await context.SaveChangesAsync();
            var service = new MineralService(context);

            var missing = await service.GetFormByIdAsync(9999);
            var found = await service.GetFormByIdAsync(mineral.Id);

            Assert.Null(missing);
            Assert.NotNull(found);
            Assert.Equal("Galena", found!.Name);
            Assert.Equal(new[] { location.Id }, found.SelectedLocationIds);
        }

        [Fact]
        public async Task GetEmptyFormAsync_LoadsLocationAndMuseumOptions()
        {
            using var context = TestDb.CreateContext();
            context.Locations.Add(new Location { Country = "Chile", RegionName = "Atacama" });
            context.Museums.Add(new Museum
            {
                Name = "Mineral Hall",
                City = "Santiago",
                Country = "Chile",
                Description = "Test museum"
            });
            await context.SaveChangesAsync();
            var service = new MineralService(context);

            var model = await service.GetEmptyFormAsync();

            Assert.Single(model.Locations);
            Assert.Single(model.Museums);
        }
    }
}