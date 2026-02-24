using Moq;
using TrueRate.FinanceService.Application.Abstractions.Repositories;
using TrueRate.FinanceService.Application.Abstractions.Security;
using TrueRate.FinanceService.Application.Features.Favorites.Queries;
using TrueRate.FinanceService.Domain.Entities;

public class GetUserFavoritesHandlerTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();

    private GetUserFavoritesHandler CreateSut()
        => new GetUserFavoritesHandler(_userRepo.Object, _currentUser.Object);

    [Fact]
    public async Task Handle_UserIsNull_ReturnsOkWithEmptyArray()
    {
        // Arrange
        var ct = CancellationToken.None;
        var userId = 1;
        _currentUser.SetupGet(x => x.UserId).Returns(userId);

        _userRepo
            .Setup(x => x.GetUserWithFavoritesAsync(userId, ct))
            .ReturnsAsync((User?)null);

        var sut = CreateSut();
        var query = new GetUserFavoritesQuery();

        // Act
        var result = await sut.Handle(query, ct);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data!);

        _userRepo.Verify(x => x.GetUserWithFavoritesAsync(userId, ct), Times.Once);
    }

    [Fact]
    public async Task Handle_UserHasNoFavorites_ReturnsOkWithEmptyArray()
    {
        // Arrange
        var ct = CancellationToken.None;
        var userId = 1;
        _currentUser.SetupGet(x => x.UserId).Returns(userId);

        var user = new User();

        _userRepo
            .Setup(x => x.GetUserWithFavoritesAsync(userId, ct))
            .ReturnsAsync(user);

        var sut = CreateSut();
        var query = new GetUserFavoritesQuery();

        // Act
        var result = await sut.Handle(query, ct);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data!);

        _userRepo.Verify(x => x.GetUserWithFavoritesAsync(userId, ct), Times.Once);
    }

    [Fact]
    public async Task Handle_UserHasFavorites_ReturnsOkWithMappedDtos()
    {
        // Arrange
        var ct = CancellationToken.None;
        var userId = 1;
        _currentUser.SetupGet(x => x.UserId).Returns(userId);

        var user = new User();
        user.FavoriteCurrencies.Add(new FavoriteCurrency("USD", "US Dollar", 90m) { Id = 1 });
        user.FavoriteCurrencies.Add(new FavoriteCurrency("EUR", "Euro", 100.5m) { Id = 2 });

        _userRepo
            .Setup(x => x.GetUserWithFavoritesAsync(userId, ct))
            .ReturnsAsync(user);

        var sut = CreateSut();
        var query = new GetUserFavoritesQuery();

        // Act
        var result = await sut.Handle(query, ct);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);

        var list = result.Data!.ToList();
        Assert.Equal(2, list.Count);

        Assert.Equal(1, list[0].Id);
        Assert.Equal("USD", list[0].CharCode);
        Assert.Equal("US Dollar", list[0].Name);
        Assert.Equal(90m, list[0].Rate);

        Assert.Equal(2, list[1].Id);
        Assert.Equal("EUR", list[1].CharCode);
        Assert.Equal("Euro", list[1].Name);
        Assert.Equal(100.5m, list[1].Rate);

        _userRepo.Verify(x => x.GetUserWithFavoritesAsync(userId, ct), Times.Once);
    }
}