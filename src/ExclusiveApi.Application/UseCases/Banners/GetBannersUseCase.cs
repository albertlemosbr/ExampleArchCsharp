using ExclusiveApi.Application.Abstractions;
using ExclusiveApi.Application.Common;
using ExclusiveApi.Application.Common.Helpers;
using ExclusiveApi.Application.DTOs;

namespace ExclusiveApi.Application.UseCases.Banners;

public class GetBannersUseCase
{
    private readonly IBannerRepository _repository;

    public GetBannersUseCase(IBannerRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<BannerDTO>> Execute(
    int pageNumber,
    int pageSize,
    string? startDate,
    string? endDate)
    {
        if (pageNumber <= 0)
            pageNumber = 1;

        if (pageSize <= 0)
            pageSize = 10;

        var resolvedStart = DateRangeHelper.ResolveStartDate(startDate);
        var resolvedEnd = DateRangeHelper.ResolveEndDate(endDate);

        if (resolvedStart > resolvedEnd)
            throw new ArgumentException("StartDate cannot be greater than EndDate.");

        return await _repository.GetBanners(
            pageNumber,
            pageSize,
            resolvedStart,
            resolvedEnd);
    }
}
