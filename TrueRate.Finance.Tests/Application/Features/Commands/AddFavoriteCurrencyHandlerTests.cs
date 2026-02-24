using Moq;
using TrueRate.Common.Exceptions;
using TrueRate.FinanceService.Application.Abstractions.Repositories;
using TrueRate.FinanceService.Application.Abstractions.Security;
using TrueRate.FinanceService.Application.Features.Favorites.Commands;
using TrueRate.FinanceService.Application.Models;
using TrueRate.FinanceService.Domain.Entities;

public class AddFavoriteCurrencyHandlerTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<ICurrencyRepository> _currencyRepo = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();

    private AddFavoriteCurrencyHandler CreateSut()
        => new AddFavoriteCurrencyHandler(_userRepo.Object, _currentUser.Object, _currencyRepo.Object);

    [Fact]
    public async Task Handle_CurrencyNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var ct = CancellationToken.None;
        _currentUser.SetupGet(x => x.UserId).Returns(1);

        _userRepo
            .Setup(x => x.GetUserWithFavoritesAsync(It.IsAny<int>(), ct))
            .ReturnsAsync(new User());

        _currencyRepo
            .Setup(x => x.GetByIdAsync(1, ct))
            .ReturnsAsync((Currency?)null);

        var sut = CreateSut();
        var cmd = new AddFavoriteCurrencyCommand(CurrencyId: 10);

        // Act
        var ex = await Assert.ThrowsAsync<NotFoundException>(() => sut.Handle(cmd, ct));

        // Assert
        Assert.Contains("Currency not found", ex.Message);
        _userRepo.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _userRepo.Verify(x => x.AddOrUpdateUser(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_CurrencyAlreadyInFavorites_ThrowsAlreadyExistException()
    {
        // Arrange
        var ct = CancellationToken.None;
        var userId = 1;
        _currentUser.SetupGet(x => x.UserId).Returns(userId);

        var user = new User();
        user.FavoriteCurrencies.Add(new FavoriteCurrency("USD", "US Dollar", 90m));

        _userRepo
            .Setup(x => x.GetUserWithFavoritesAsync(userId, ct))
            .ReturnsAsync(user);

        var currency = new Currency
        {
            Id = 1,
            CharCode = "USD",
            Name = "US Dollar",
            ValueRub = 92m
        };

        _currencyRepo
            .Setup(x => x.GetByIdAsync(1, ct))
            .ReturnsAsync(currency);

        var sut = CreateSut();
        var cmd = new AddFavoriteCurrencyCommand(CurrencyId: 1);

        // Act + Assert
        await Assert.ThrowsAsync<AlreadyExistException>(() => sut.Handle(cmd, ct));

        _userRepo.Verify(x => x.AddOrUpdateUser(It.IsAny<User>()), Times.Never);
        _userRepo.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_UserExists_AddsFavorite_Saves_AndReturnsDtos()
    {
        // Arrange
        var ct = CancellationToken.None;
        var userId = 1;
        _currentUser.SetupGet(x => x.UserId).Returns(userId);

        var user = new User();

        _userRepo
            .Setup(x => x.GetUserWithFavoritesAsync(userId, ct))
            .ReturnsAsync(user);

        var currency = new Currency
        {
            Id = 5,
            CharCode = "EUR",
            Name = "Euro",
            ValueRub = 100.5m
        };

        _currencyRepo
            .Setup(x => x.GetByIdAsync(5, ct))
            .ReturnsAsync(currency);

        _userRepo
            .Setup(x => x.AddOrUpdateUser(It.IsAny<User>()));

        _userRepo
            .Setup(x => x.SaveChangesAsync(ct))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();
        var cmd = new AddFavoriteCurrencyCommand(CurrencyId: 5);

        // Act
        var result = await sut.Handle(cmd, ct);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);

        var list = result.Data!.ToList();
        Assert.Single(list);

        var dto = list[0];
        Assert.Equal("EUR", dto.CharCode);
        Assert.Equal("Euro", dto.Name);
        Assert.Equal(100.5m, dto.Rate);

        _userRepo.Verify(x => x.AddOrUpdateUser(It.Is<User>(u => u.FavoriteCurrencies.Any(fc => fc.CharCode == "EUR"))), Times.Once);
        _userRepo.Verify(x => x.SaveChangesAsync(ct), Times.Once);
    }

    [Fact]
    public async Task Handle_UserIsNull_CreatesNewUser_AddsFavorite_AndSaves()
    {
        // Arrange
        var ct = CancellationToken.None;
        var userId = 1;
        _currentUser.SetupGet(x => x.UserId).Returns(userId);

        _userRepo
            .Setup(x => x.GetUserWithFavoritesAsync(userId, ct))
            .ReturnsAsync((User?)null);

        var currency = new Currency
        {
            Id = 2,
            CharCode = "GBP",
            Name = "Pound Sterling",
            ValueRub = 120m
        };

        _currencyRepo
            .Setup(x => x.GetByIdAsync(2, ct))
            .ReturnsAsync(currency);

        _userRepo
            .Setup(x => x.AddOrUpdateUser(It.IsAny<User>()));

        _userRepo
            .Setup(x => x.SaveChangesAsync(ct))
            .Returns(Task.CompletedTask);

        var sut = CreateSut();
        var cmd = new AddFavoriteCurrencyCommand(CurrencyId: 2);

        // Act
        var result = await sut.Handle(cmd, ct);

        // Assert
        Assert.True(result.Success);
        Assert.Single(result.Data!);
        Assert.Equal("GBP", result.Data!.First().CharCode);

        _userRepo.Verify(x => x.AddOrUpdateUser(It.Is<User>(u => u.FavoriteCurrencies.Any(fc => fc.CharCode == "GBP"))), Times.Once);
        _userRepo.Verify(x => x.SaveChangesAsync(ct), Times.Once);
    }

}