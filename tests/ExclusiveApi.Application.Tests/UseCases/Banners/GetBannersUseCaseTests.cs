using ExclusiveApi.Application.Abstractions;
using ExclusiveApi.Application.Common;
using ExclusiveApi.Application.DTOs;
using ExclusiveApi.Application.UseCases.Banners;
using Moq;
using Xunit;

namespace ExclusiveApi.Application.Tests;

public class GetBannersUseCaseTests
{
    private readonly Mock<IBannerRepository> _repositoryMock;
    private readonly GetBannersUseCase _useCase;

    public GetBannersUseCaseTests()
    {
        _repositoryMock = new Mock<IBannerRepository>();
        _useCase = new GetBannersUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task Should_Default_PageNumber_And_PageSize_When_Invalid()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetBanners(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>()))
            .ReturnsAsync(new PagedResult<BannerDTO>(
                new List<BannerDTO>(),
                0,
                1,
                10));

        // Act
        await _useCase.Execute(0, 0, null, null);

        // Assert
        _repositoryMock.Verify(r => r.GetBanners(
            1,
            10,
            It.IsAny<DateTime>(),
            It.IsAny<DateTime>()),
            Times.Once);
    }

    [Fact]
    public async Task Should_Throw_When_StartDate_Greater_Than_EndDate()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _useCase.Execute(
                1,
                10,
                "2025-12-31",
                "2025-01-01"));
    }

    [Fact]
    public async Task Should_Call_Repository_With_Resolved_Dates()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetBanners(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>()))
            .ReturnsAsync(new PagedResult<BannerDTO>(
                new List<BannerDTO>(),
                0,
                1,
                10));

        // Act
        await _useCase.Execute(
            1,
            10,
            "2025-01-01",
            "2025-01-31");

        // Assert
        _repositoryMock.Verify(r => r.GetBanners(
            1,
            10,
            It.Is<DateTime>(d => d.Year == 2025),
            It.Is<DateTime>(d => d.Year == 2025)),
            Times.Once);
    }
}
