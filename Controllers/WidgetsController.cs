using MediatR;
using Microsoft.AspNetCore.Mvc;
using WidgetsNet.Features.Widgets.Commands;
using WidgetsNet.Features.Widgets.Dtos;
using WidgetsNet.Features.Widgets.Queries;

namespace WidgetsNet.Controllers;

[ApiController]
[Route("v1/widgets")]
public class WidgetsController : ControllerBase
{
    private readonly IMediator _mediator;
    public WidgetsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetWidgets(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetWidgetsQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{widgetId:guid}", Name = "GetWidget")]
    public async Task<IActionResult> GetWidget(Guid widgetId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetWidgetQuery(widgetId), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddWidget([FromBody] AddWidgetRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new AddWidgetCommand(request.Name, request.Description, request.Price), ct);
        return CreatedAtRoute("GetWidget", new { widgetId = result.Id }, result);
    }

    [HttpPut("{widgetId:guid}")]
    public async Task<IActionResult> UpdateWidget(Guid widgetId, [FromBody] UpdateWidgetRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new UpdateWidgetCommand(widgetId, request.Name, request.Description, request.Price), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{widgetId:guid}")]
    public async Task<IActionResult> DeleteWidget(Guid widgetId, CancellationToken ct)
    {
        var deleted = await _mediator.Send(new DeleteWidgetCommand(widgetId), ct);
        return deleted ? NoContent() : NotFound();
    }
}
