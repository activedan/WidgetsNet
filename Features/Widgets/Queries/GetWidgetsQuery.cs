using MediatR;
using Microsoft.EntityFrameworkCore;
using WidgetsNet.Data;
using WidgetsNet.Features.Widgets.Dtos;

namespace WidgetsNet.Features.Widgets.Queries;

public record GetWidgetsQuery() : IRequest<IReadOnlyList<WidgetDto>>;

public class GetWidgetsQueryHandler : IRequestHandler<GetWidgetsQuery, IReadOnlyList<WidgetDto>>
{
    private readonly AppDbContext _db;
    public GetWidgetsQueryHandler(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<WidgetDto>> Handle(GetWidgetsQuery request, CancellationToken ct)
        => await _db.Widgets
            .Select(w => new WidgetDto(w.Id, w.Name, w.Description, w.Price))
            .ToListAsync(ct);
}
