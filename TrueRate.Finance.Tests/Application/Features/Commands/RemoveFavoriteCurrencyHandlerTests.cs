using Moq;
using TrueRate.Common.Exceptions;
using TrueRate.FinanceService.Application.Abstractions.Repositories;
using TrueRate.FinanceService.Application.Abstractions.Security;
using TrueRate.FinanceService.Application.Features.Favorites.Commands;
using TrueRate.FinanceService.Domain.Entities;

public class RemoveFavoriteCurrencyHandlerTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();

    private RemoveFavoriteCurrencyHandler CreateSut()
        => new RemoveFavoriteCurrencyHandler(_userRepo.Object, _currentUser.Object);

    [Fact]
    public async Task Handle_UserNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var ct = CancellationToken.None;
        var userId = 1;
        _currentUser.SetupGet(x => x.UserId).Returns(userId);

        _userRepo
            .Setup(x => x.GetUserWithFavoritesAsync(userId, ct))
            .ReturnsAsync((User?)null);

        var sut = CreateSut();
        var cmd = new RemoveFavoriteCurrencyCommand(CurrencyId: 1);

        // Act
        var ex = await Assert.ThrowsAsync<NotFoundException>(() => sut.Handle(cmd, ct));

        // Assert
        Assert.Contains("User not found", ex.Message);
        _userRepo.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_CurrencyNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var ct = CancellationToken.None;
        var userId = 1;
        _currentUser.SetupGet(x => x.UserId).Returns(userId);

        var user = new User();
        user.FavoriteCurrencies.Add(new FavoriteCurrency("USD", "US Dollar", 90m) { Id = 1 });
        user.FavoriteCurrencies.Add(new FavoriteCurrency("EUR", "Euro", 100m) { Id = 2 });

        _userRepo
            .Setup(x => x.GetUserWithFavoritesAsync(userId, ct))
            .ReturnsAsync(user);

        var sut = CreateSut();
        var cmd = new RemoveFavoriteCurrencyCommand(CurrencyId: 999);

        // Act
        var ex = await Assert.ThrowsAsync<NotFoundException>(() => sut.Handle(cmd, ct));

        // Assert
        Assert.Contains("Currency not found", ex.Message);
        _userRepo.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Success_RemovesCurrency_Saves_AndReturnsRemainingDtos()
    {
        // Arrange
        var ct = CancellationToken.None;
        var userId = 1;
        _currentUser.SetupGet(x => x.UserId).Returns(userId);

        var user = new User();
        user.FavoriteCurrencies.Add(new FavoriteCurrency("USD", "US Dollar", 90m) { Id = 1 });
        user.FavoriteCurrencies.Add(new FavoriteCurrency("EUR", "Euro", 100m) { Id = 2 });

        _userRepo
            .Setup(x => x.GetUserWithFavoritesAsync(userId, ct))
            .ReturnsAsync(user);

        _userRepo
            .Setup(x => x.SaveChangesAsync(ct))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();
        var cmd = new RemoveFavoriteCurrencyCommand(CurrencyId: 2);

        // Act
        var result = await sut.Handle(cmd, ct);

        // Assert (состояние)
        Assert.Single(user.FavoriteCurrencies);
        Assert.Equal("USD", user.FavoriteCurrencies.First().CharCode);


        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);

        Assert.Single(result.Data!);
        Assert.Equal("USD", result.Data!.First().CharCode);

        _userRepo.Verify(x => x.SaveChangesAsync(ct), Times.Once);
    }
}