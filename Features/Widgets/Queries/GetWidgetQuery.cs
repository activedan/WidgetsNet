using MediatR;
using Microsoft.EntityFrameworkCore;
using WidgetsNet.Data;
using WidgetsNet.Features.Widgets.Dtos;

namespace WidgetsNet.Features.Widgets.Queries;

public record GetWidgetQuery(Guid WidgetId) : IRequest<WidgetDto?>;

public class GetWidgetQueryHandler : IRequestHandler<GetWidgetQuery, WidgetDto?>
{
    private readonly AppDbContext _db;
    public GetWidgetQueryHandler(AppDbContext db) => _db = db;

    public async Task<WidgetDto?> Handle(GetWidgetQuery request, CancellationToken ct)
        => await _db.Widgets
            .Where(w => w.Id == request.WidgetId)
            .Select(w => new WidgetDto(w.Id, w.Name, w.Description, w.Price))
            .FirstOrDefaultAsync(ct);
}
