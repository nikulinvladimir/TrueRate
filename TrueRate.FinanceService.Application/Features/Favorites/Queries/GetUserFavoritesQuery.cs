using MediatR;
using TrueRate.Common.Models;
using TrueRate.FinanceService.Application.Abstractions.Repositories;
using TrueRate.FinanceService.Application.Abstractions.Security;
using TrueRate.FinanceService.Application.DTOs;

namespace TrueRate.FinanceService.Application.Features.Favorites.Queries;
public sealed record GetUserFavoritesQuery() : IRequest<ResponseData<IReadOnlyList<CurrencyRateDto>>>;
public sealed class GetUserFavoritesHandler: IRequestHandler<GetUserFavoritesQuery, ResponseData<IReadOnlyList<CurrencyRateDto>>>
{
    private readonly IUserRepository _favorites;
    private readonly ICurrentUserService _currentUser;

    public GetUserFavoritesHandler(
        IUserRepository favorites,
        ICurrentUserService currentUser)
    {
        _favorites = favorites;
        _currentUser = currentUser;
    }

    public async Task<ResponseData<IReadOnlyList<CurrencyRateDto>>> Handle(GetUserFavoritesQuery request, CancellationToken cancellationToken)
    {

        var user = await _favorites.GetUserWithFavoritesAsync(_currentUser.UserId, cancellationToken);

        if (user is null || user.FavoriteCurrencies.Count == 0)
            return ResponseData<IReadOnlyList<CurrencyRateDto>>.Ok(Array.Empty<CurrencyRateDto>());

        return ResponseData<IReadOnlyList<CurrencyRateDto>>.Ok(
            user.FavoriteCurrencies.Select(x=> new CurrencyRateDto(x.Id,x.CharCode,x.Name,x.Rate)).ToList());
    }
}
