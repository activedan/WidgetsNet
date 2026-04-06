using MediatR;
using Microsoft.EntityFrameworkCore;
using WidgetsNet.Data;
using WidgetsNet.Domain;
using WidgetsNet.Features.Orders.Dtos;

namespace WidgetsNet.Features.Orders.Commands;

public record UpdateOrderWidgetEntry(Guid WidgetId, int Quantity);
public record UpdateOrderCommand(Guid OrderId, IList<UpdateOrderWidgetEntry> Widgets) : IRequest<OrderDto?>;

public class UpdateOrderCommandHandler : IRequestHandler<UpdateOrderCommand, OrderDto?>
{
    private readonly AppDbContext _db;
    public UpdateOrderCommandHandler(AppDbContext db) => _db = db;

    public async Task<OrderDto?> Handle(UpdateOrderCommand request, CancellationToken ct)
    {
        var order = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.OrderWidgets)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, ct);
        if (order is null) return null;

        // "Delete-all + re-add" strategy: clear the current widget list and
        // replace it wholesale. Simpler and more teachable than a diff approach.
        // Note: OrderWidget rows must be removed before re-adding to avoid PK conflicts.
        _db.OrderWidgets.RemoveRange(order.OrderWidgets);

        var widgetIds = request.Widgets.Select(w => w.WidgetId).Distinct().ToList();
        var widgets = await _db.Widgets
            .Where(w => widgetIds.Contains(w.Id))
            .ToListAsync(ct);

        foreach (var entry in request.Widgets)
        {
            _db.OrderWidgets.Add(new OrderWidget
            {
                OrderId  = order.Id,
                WidgetId = entry.WidgetId,
                Quantity = entry.Quantity
            });
        }

        await _db.SaveChangesAsync(ct);

        return new OrderDto(
            order.Id,
            order.UserId,
            order.User.Name,
            order.CreatedAt,
            widgets
                .Join(request.Widgets,
                    w => w.Id,
                    e => e.WidgetId,
                    (w, e) => new OrderWidgetDto(w.Id, w.Name, e.Quantity, w.Price))
                .ToList());
    }
}
