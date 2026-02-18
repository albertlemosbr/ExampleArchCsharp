using ExclusiveApi.Application.Common;
using ExclusiveApi.Application.DTOs;

namespace ExclusiveApi.Application.Abstractions;

public interface IBannerRepository
{
    Task<PagedResult<BannerDTO>> GetBanners(
    int pageNumber,
    int pageSize,
    DateTime? startDate,
    DateTime? endDate);
}