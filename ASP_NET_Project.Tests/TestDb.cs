using ASP_NET_Project.Data;
using ASP_NET_Project.Data.Enum;
using ASP_NET_Project.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP_NET_Project.Tests
{
    public static class TestDb
    {
        public static MineralApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<MineralApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new MineralApplicationDbContext(options);
        }

        public static async Task<Mineral> AddMineralAsync(
            MineralApplicationDbContext context,
            string name = "Zircon",
            MineralCategory category = MineralCategory.Silicate)
        {
            var mineral = new Mineral
            {
                Name = name,
                Category = category,
                Colors = "Brown",
                Luster = "Vitreous",
                MohsScale = "7"
            };

            context.Minerals.Add(mineral);
            await context.SaveChangesAsync();
            return mineral;
        }
    }
}