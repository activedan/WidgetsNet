using MediatR;
using Microsoft.EntityFrameworkCore;
using WidgetsNet.Data;
using WidgetsNet.Features.Orders.Dtos;

namespace WidgetsNet.Features.Orders.Queries;

public record GetOrderQuery(Guid OrderId) : IRequest<OrderDto?>;

public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, OrderDto?>
{
    private readonly AppDbContext _db;
    public GetOrderQueryHandler(AppDbContext db) => _db = db;

    public async Task<OrderDto?> Handle(GetOrderQuery request, CancellationToken ct)
        => await _db.Orders
            .Include(o => o.User)
            .Include(o => o.OrderWidgets)
                .ThenInclude(ow => ow.Widget)
            .Where(o => o.Id == request.OrderId)
            .Select(o => new OrderDto(
                o.Id,
                o.UserId,
                o.User.Name,
                o.CreatedAt,
                o.OrderWidgets
                    .Select(ow => new OrderWidgetDto(ow.WidgetId, ow.Widget.Name, ow.Quantity, ow.Widget.Price))
                    .ToList()))
            .FirstOrDefaultAsync(ct);
}
