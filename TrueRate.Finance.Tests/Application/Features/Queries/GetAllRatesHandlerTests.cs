using Moq;
using TrueRate.FinanceService.Application.Abstractions.Repositories;
using TrueRate.FinanceService.Application.Features.Favorites.Queries;
using TrueRate.FinanceService.Application.Models;

public class GetAllRatesHandlerTests
{
    [Fact]
    public async Task Handle_ReturnsOk_WithMappedDtos_AndCallsRepositoryOnce()
    {
        // Arrange
        var ct = CancellationToken.None;

        var repo = new Mock<ICurrencyRepository>();

        var currencies = new List<Currency>
        {
            new Currency { Id = 1, CharCode = "USD", Name = "US Dollar", ValueRub = 90m },
            new Currency { Id = 2, CharCode = "EUR", Name = "Euro",     ValueRub = 100.5m }
        };

        repo.Setup(r => r.GetAllAsync(ct))
            .ReturnsAsync(currencies);

        var sut = new GetAllRatesHandler(repo.Object);
        var query = new GetAllCurrencyQuery();

        // Act
        var result = await sut.Handle(query, ct);

        // Assert
        Assert.NotNull(result);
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

        repo.Verify(r => r.GetAllAsync(ct), Times.Once);
    }
}