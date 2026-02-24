using MediatR;
using TrueRate.Common.Models;
using TrueRate.FinanceService.Application.Abstractions.Repositories;
using TrueRate.FinanceService.Application.DTOs;

namespace TrueRate.FinanceService.Application.Features.Favorites.Queries;
public sealed record GetAllCurrencyQuery() : IRequest<ResponseData<IReadOnlyList<CurrencyRateDto>>>;

public sealed class GetAllRatesHandler
    : IRequestHandler<GetAllCurrencyQuery, ResponseData<IReadOnlyList<CurrencyRateDto>>>
{
    private readonly ICurrencyRepository _rates;

    public GetAllRatesHandler(ICurrencyRepository rates)
    {
        _rates = rates;
    }

    public async Task<ResponseData<IReadOnlyList<CurrencyRateDto>>> Handle(GetAllCurrencyQuery request, CancellationToken ct)
    {
        var currencies = await _rates.GetAllAsync(ct);

        return ResponseData<IReadOnlyList<CurrencyRateDto>>.Ok(
            currencies.Select(x => new CurrencyRateDto(x.Id, x.CharCode, x.Name, x.ValueRub)).ToList());
    }
}