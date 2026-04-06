using MediatR;
using Microsoft.EntityFrameworkCore;
using WidgetsNet.Data;
using WidgetsNet.Features.Orders.Dtos;

namespace WidgetsNet.Features.Orders.Queries;

public record GetOrdersQuery() : IRequest<IReadOnlyList<OrderDto>>;

public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, IReadOnlyList<OrderDto>>
{
    private readonly AppDbContext _db;
    public GetOrdersQueryHandler(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<OrderDto>> Handle(GetOrdersQuery request, CancellationToken ct)
        // Two-level eager load: Order → OrderWidgets → Widget
        // This is the key EF Core pattern for traversing a many-to-many join table.
        => await _db.Orders
            .Include(o => o.User)
            .Include(o => o.OrderWidgets)
                .ThenInclude(ow => ow.Widget)
            .Select(o => new OrderDto(
                o.Id,
                o.UserId,
                o.User.Name,
                o.CreatedAt,
                o.OrderWidgets
                    .Select(ow => new OrderWidgetDto(ow.WidgetId, ow.Widget.Name, ow.Quantity, ow.Widget.Price))
                    .ToList()))
            .ToListAsync(ct);
}
