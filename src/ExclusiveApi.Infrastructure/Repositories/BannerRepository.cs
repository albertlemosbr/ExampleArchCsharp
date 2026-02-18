using ExclusiveApi.Application.Abstractions;
using ExclusiveApi.Application.Common;
using ExclusiveApi.Application.DTOs;
using ExclusiveApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ExclusiveApi.Infrastructure.Repositories;

public class BannerRepository : IBannerRepository
{
    private readonly AppDbContext _context;

    public BannerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<BannerDTO>> GetBanners(
        int pageNumber,
        int pageSize,
        DateTime? startDate,
        DateTime? endDate)
    {
        if (pageNumber <= 0)
            pageNumber = 1;

        if (pageSize <= 0)
            pageSize = 10;

        var query = _context.Banners
            .AsNoTracking()
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(x => x.CreatedAt >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(x => x.CreatedAt <= endDate.Value);

        var totalRecords = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new BannerDTO
            {
                Id = x.Id,
                Position = x.Position,
                MobileURL = x.MobileUrl,
                DesktopURL = x.DesktopUrl,
                DesktopTargetURL = x.DesktopTargetUrl,
                MobileTargetURL = x.MobileTargetUrl,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
                CampaignName = x.CampaignName
            })
            .ToListAsync();

        return new PagedResult<BannerDTO>(
            items,
            totalRecords,
            pageNumber,
            pageSize
        );
    }
}
