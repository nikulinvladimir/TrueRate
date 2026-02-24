using MediatR;
using TrueRate.Common.Exceptions;
using TrueRate.Common.Models;
using TrueRate.FinanceService.Application.Abstractions.Repositories;
using TrueRate.FinanceService.Application.Abstractions.Security;
using TrueRate.FinanceService.Application.DTOs;

namespace TrueRate.FinanceService.Application.Features.Favorites.Commands;

public sealed record RemoveFavoriteCurrencyCommand(int CurrencyId) : IRequest<ResponseData<IReadOnlyList<CurrencyRateDto>>>;

public sealed class RemoveFavoriteCurrencyHandler : IRequestHandler<RemoveFavoriteCurrencyCommand, ResponseData<IReadOnlyList<CurrencyRateDto>>>
{
    private readonly IUserRepository _favorites;
    private readonly ICurrentUserService _currentUser;

    public RemoveFavoriteCurrencyHandler(IUserRepository favorites, ICurrentUserService currentUser)
    {
        _favorites = favorites;
        _currentUser = currentUser;
    }

    public async Task<ResponseData<IReadOnlyList<CurrencyRateDto>>> Handle(RemoveFavoriteCurrencyCommand request, CancellationToken ct)
    {

        var user = await _favorites.GetUserWithFavoritesAsync(_currentUser.UserId, ct);

        if (user is null)
            throw new NotFoundException("User not found"); ;

        var currency = user.FavoriteCurrencies.FirstOrDefault(x => x.Id == request.CurrencyId);

        if (currency is null)
            throw new NotFoundException("Currency not found"); ;

        user.FavoriteCurrencies.Remove(currency);

        await _favorites.SaveChangesAsync(ct);

        return ResponseData<IReadOnlyList<CurrencyRateDto>>.Ok(
            user.FavoriteCurrencies.Select(x => new CurrencyRateDto(x.Id, x.CharCode, x.Name, x.Rate)).ToList());
    }
}
