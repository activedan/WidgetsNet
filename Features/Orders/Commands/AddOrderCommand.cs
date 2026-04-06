using MediatR;
using Microsoft.EntityFrameworkCore;
using WidgetsNet.Data;
using WidgetsNet.Domain;
using WidgetsNet.Features.Orders.Dtos;

namespace WidgetsNet.Features.Orders.Commands;

public record AddOrderWidgetEntry(Guid WidgetId, int Quantity);
public record AddOrderCommand(Guid UserId, IList<AddOrderWidgetEntry> Widgets) : IRequest<OrderDto?>;

public class AddOrderCommandHandler : IRequestHandler<AddOrderCommand, OrderDto?>
{
    private readonly AppDbContext _db;
    public AddOrderCommandHandler(AppDbContext db) => _db = db;

    public async Task<OrderDto?> Handle(AddOrderCommand request, CancellationToken ct)
    {
        // Validate the user exists
        var user = await _db.Users.FindAsync(new object[] { request.UserId }, ct);
        if (user is null) return null;

        // Validate all supplied widget IDs exist
        var widgetIds = request.Widgets.Select(w => w.WidgetId).Distinct().ToList();
        var widgets = await _db.Widgets
            .Where(w => widgetIds.Contains(w.Id))
            .ToListAsync(ct);
        if (widgets.Count != widgetIds.Count) return null;

        var order = new Order
        {
            Id        = Guid.NewGuid(),
            UserId    = request.UserId,
            CreatedAt = DateTime.UtcNow
        };
        _db.Orders.Add(order);

        // Insert the join-table rows
        foreach (var entry in request.Widgets)
        {
            _db.OrderWidgets.Add(new OrderWidget
            {
                OrderId  = order.Id,
                WidgetId = entry.WidgetId,
                Quantity = entry.Quantity
            });
        }

        // EF issues the INSERT for Order and all OrderWidget rows in a single transaction
        await _db.SaveChangesAsync(ct);

        return new OrderDto(
            order.Id,
            order.UserId,
            user.Name,
            order.CreatedAt,
            widgets
                .Join(request.Widgets,
                    w => w.Id,
                    e => e.WidgetId,
                    (w, e) => new OrderWidgetDto(w.Id, w.Name, e.Quantity, w.Price))
                .ToList());
    }
}
