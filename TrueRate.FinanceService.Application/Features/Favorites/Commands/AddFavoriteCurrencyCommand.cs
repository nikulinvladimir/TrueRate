using MediatR;
using TrueRate.Common.Exceptions;
using TrueRate.Common.Models;
using TrueRate.FinanceService.Application.Abstractions.Repositories;
using TrueRate.FinanceService.Application.Abstractions.Security;
using TrueRate.FinanceService.Application.DTOs;
using TrueRate.FinanceService.Domain.Entities;

namespace TrueRate.FinanceService.Application.Features.Favorites.Commands;

public sealed record AddFavoriteCurrencyCommand(int CurrencyId) : IRequest<ResponseData<IReadOnlyList<CurrencyRateDto>>>;


public sealed class AddFavoriteCurrencyHandler : IRequestHandler<AddFavoriteCurrencyCommand, ResponseData<IReadOnlyList<CurrencyRateDto>>>
{
    private readonly IUserRepository _userRepository;
    private readonly ICurrencyRepository _currencyRatesReadRepository;
    private readonly ICurrentUserService _currentUser;

    public AddFavoriteCurrencyHandler(IUserRepository favorites, ICurrentUserService currentUser, ICurrencyRepository currencyRatesReadRepository)
    {
        _userRepository = favorites;
        _currentUser = currentUser;
        _currencyRatesReadRepository = currencyRatesReadRepository;
    }

    public async Task<ResponseData<IReadOnlyList<CurrencyRateDto>>> Handle(AddFavoriteCurrencyCommand request, CancellationToken ct)
    {

        var user = await _userRepository.GetUserWithFavoritesAsync(_currentUser.UserId, ct);

        if (user is null)
            user = new User();

        var currency = await _currencyRatesReadRepository.GetByIdAsync(request.CurrencyId, ct);

        if (currency is null)
            throw new NotFoundException("Currency not found");

        if(user.FavoriteCurrencies.Any(x=>x.CharCode==currency.CharCode))
            throw new AlreadyExistException();

        var newFavoritCurrency = new FavoriteCurrency(currency.CharCode, currency.Name, currency.ValueRub);

        user.FavoriteCurrencies.Add(newFavoritCurrency);

        _userRepository.AddOrUpdateUser(user);

        await _userRepository.SaveChangesAsync(ct);

        return ResponseData<IReadOnlyList<CurrencyRateDto>>.Ok(
            user.FavoriteCurrencies.Select(x => new CurrencyRateDto(x.Id, x.CharCode, x.Name, x.Rate)).ToList());
    }
}
