using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.PriceLists.Commands.CreatePriceList;
using LinearFactory.Application.Features.PriceLists.Commands.UpdatePriceList;
using LinearFactory.Application.Features.PriceLists.Commands.AddPriceListItem;
using LinearFactory.Application.Features.PriceLists.Commands.UpdatePrice;
using LinearFactory.Application.Features.PriceLists.Queries.GetActivePriceList;
using LinearFactory.Application.Features.PriceLists.Queries.GetProductPrice;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PriceListsController : ControllerBase
{
    private readonly IMediator _mediator;
    public PriceListsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [Authorize(Roles = "Admin,Manager,SalesManager")]
    public async Task<IActionResult> GetActive() =>
        Ok(await _mediator.Send(new GetActivePriceListQuery()));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] CreatePriceListCommand command)
    {
        var result = await _mediator.Send(command);
        return Created(string.Empty, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePriceListCommand command)
    {
        if (command.Id != id)
            return BadRequest("Route id does not match command id.");
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpPost("{id:int}/items")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> AddItem(int id, [FromBody] AddPriceListItemCommand command)
    {
        if (command.PriceListId != id)
            return BadRequest("Route id does not match command PriceListId.");
        var result = await _mediator.Send(command);
        return Created(string.Empty, result);
    }

    [HttpPatch("{id:int}/items/{itemId:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> UpdatePrice(int id, int itemId, [FromBody] UpdatePriceCommand command)
    {
        if (command.PriceListItemId != itemId)
            return BadRequest("Route itemId does not match command PriceListItemId.");
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpGet("product-price/{productId:int}")]
    public async Task<IActionResult> GetProductPrice(int productId, [FromQuery] int quantity = 1) =>
        Ok(await _mediator.Send(new GetProductPriceQuery(productId, quantity)));
}
