using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LinearFactory.Application.Features.Products.Commands.CreateProduct;
using LinearFactory.Application.Features.Products.Commands.UpdateProduct;
using LinearFactory.Application.Features.Products.Commands.DeleteProduct;
using LinearFactory.Application.Features.Products.Queries.GetAllProducts;
using LinearFactory.Application.Features.Products.Queries.GetProductById;
using LinearFactory.Application.Features.Products.Queries.GetBomTree;
using LinearFactory.Application.Features.Products.Queries.GetProductsByCategory;

namespace LinearFactory.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ProductsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _mediator.Send(new GetAllProductsQuery()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(await _mediator.Send(new GetProductByIdQuery(id)));

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductCommand command)
    {
        if (command.Id != id)
            return BadRequest("Route id does not match command id.");
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _mediator.Send(new DeleteProductCommand(id));
        return NoContent();
    }

    [HttpGet("{id:int}/bom-tree")]
    public async Task<IActionResult> GetBomTree(int id) =>
        Ok(await _mediator.Send(new GetBomTreeQuery(id)));

    [HttpGet("by-category/{categoryId:int}")]
    public async Task<IActionResult> GetByCategory(int categoryId) =>
        Ok(await _mediator.Send(new GetProductsByCategoryQuery(categoryId)));
}
