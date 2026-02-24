using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrueRate.FinanceService.Application.Features.Favorites.Queries;

namespace TrueRate.FinanceService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class CurrencyController : ControllerBase
{
    private readonly IMediator _mediator;

    public CurrencyController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet()]
    public async Task<IActionResult> GetAllCurrency(CancellationToken ct)
    {
        var data = await _mediator.Send(new GetAllCurrencyQuery(), ct);
        return Ok(data);
    }
}
