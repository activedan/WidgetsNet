using MediatR;
using Microsoft.AspNetCore.Mvc;
using WidgetsNet.Features.Orders.Commands;
using WidgetsNet.Features.Orders.Dtos;
using WidgetsNet.Features.Orders.Queries;

namespace WidgetsNet.Controllers;

[ApiController]
[Route("v1/orders")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    public OrdersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetOrders(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetOrdersQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{orderId:guid}", Name = "GetOrder")]
    public async Task<IActionResult> GetOrder(Guid orderId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetOrderQuery(orderId), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddOrder([FromBody] AddOrderRequest request, CancellationToken ct)
    {
        var entries = request.Widgets
            .Select(w => new AddOrderWidgetEntry(w.WidgetId, w.Quantity))
            .ToList();
        var result = await _mediator.Send(new AddOrderCommand(request.UserId, entries), ct);
        return result is null
            ? BadRequest("User or one or more Widget IDs were not found.")
            : CreatedAtRoute("GetOrder", new { orderId = result.Id }, result);
    }

    [HttpPut("{orderId:guid}")]
    public async Task<IActionResult> UpdateOrder(Guid orderId, [FromBody] UpdateOrderRequest request, CancellationToken ct)
    {
        var entries = request.Widgets
            .Select(w => new UpdateOrderWidgetEntry(w.WidgetId, w.Quantity))
            .ToList();
        var result = await _mediator.Send(new UpdateOrderCommand(orderId, entries), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{orderId:guid}")]
    public async Task<IActionResult> DeleteOrder(Guid orderId, CancellationToken ct)
    {
        var deleted = await _mediator.Send(new DeleteOrderCommand(orderId), ct);
        return deleted ? NoContent() : NotFound();
    }
}
