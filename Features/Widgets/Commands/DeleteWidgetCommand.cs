using MediatR;
using WidgetsNet.Data;

namespace WidgetsNet.Features.Widgets.Commands;

public record DeleteWidgetCommand(Guid WidgetId) : IRequest<bool>;

public class DeleteWidgetCommandHandler : IRequestHandler<DeleteWidgetCommand, bool>
{
    private readonly AppDbContext _db;
    public DeleteWidgetCommandHandler(AppDbContext db) => _db = db;

    public async Task<bool> Handle(DeleteWidgetCommand request, CancellationToken ct)
    {
        var widget = await _db.Widgets.FindAsync(new object[] { request.WidgetId }, ct);
        if (widget is null) return false;

        _db.Widgets.Remove(widget);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
