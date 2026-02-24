using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrueRate.FinanceService.Application.Features.Favorites.Commands;
using TrueRate.FinanceService.Application.Features.Favorites.Queries;

namespace TrueRate.FinanceService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class FavoritController : ControllerBase
{
    private readonly IMediator _mediator;

    public FavoritController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetUserFavorites(CancellationToken ct)
    {
        var data = await _mediator.Send(new GetUserFavoritesQuery(), ct);
        return Ok(data);
    }

    [HttpPost("{currencyId:int}")]
    public async Task<IActionResult> Add(int currencyId, CancellationToken ct)
    {
        var data = await _mediator.Send(new AddFavoriteCurrencyCommand(currencyId), ct);
        return Ok(data);
    }

    [HttpDelete("{currencyId:int}")]
    public async Task<IActionResult> Remove(int currencyId, CancellationToken ct)
    {
        var data = await _mediator.Send(new RemoveFavoriteCurrencyCommand(currencyId), ct);
        return Ok(data);
    }
}
