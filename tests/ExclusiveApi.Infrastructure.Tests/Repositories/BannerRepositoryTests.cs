using ExclusiveApi.Infrastructure.Persistence;
using ExclusiveApi.Infrastructure.Repositories;
using ExclusiveApi.Domain.Entities.Banners;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ExclusiveApi.Infrastructure.Tests.Repositories;

public class BannerRepositoryTests
{
    private async Task<AppDbContext> CreateDbContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new AppDbContext(options);

        await context.Database.EnsureCreatedAsync();

        return context;
    }

    [Fact]
    public async Task Should_Return_Paginated_Banners()
    {
        // Arrange
        var context = await CreateDbContext();

        var banner1 = new Banner(
            "Top",
            "m1",
            "d1",
            "dt1",
            "mt1",
            "Campaign 1");

        var banner2 = new Banner(
            "Bottom",
            "m2",
            "d2",
            "dt2",
            "mt2",
            "Campaign 2");

        context.Banners.AddRange(banner1, banner2);
        await context.SaveChangesAsync();

        var repository = new BannerRepository(context);

        // Act
        var result = await repository.GetBanners(
            pageNumber: 1,
            pageSize: 1,
            startDate: new DateTime(1900, 1, 1),
            endDate: new DateTime(3000, 1, 1));

        // Assert
        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(1, result.Items.Count);
    }
}
