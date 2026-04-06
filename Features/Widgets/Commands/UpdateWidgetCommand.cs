using MediatR;
using WidgetsNet.Data;
using WidgetsNet.Features.Widgets.Dtos;

namespace WidgetsNet.Features.Widgets.Commands;

public record UpdateWidgetCommand(Guid WidgetId, string Name, string Description, decimal Price) : IRequest<WidgetDto?>;

public class UpdateWidgetCommandHandler : IRequestHandler<UpdateWidgetCommand, WidgetDto?>
{
    private readonly AppDbContext _db;
    public UpdateWidgetCommandHandler(AppDbContext db) => _db = db;

    public async Task<WidgetDto?> Handle(UpdateWidgetCommand request, CancellationToken ct)
    {
        var widget = await _db.Widgets.FindAsync(new object[] { request.WidgetId }, ct);
        if (widget is null) return null;

        widget.Name        = request.Name;
        widget.Description = request.Description;
        widget.Price       = request.Price;
        await _db.SaveChangesAsync(ct);
        return new WidgetDto(widget.Id, widget.Name, widget.Description, widget.Price);
    }
}
