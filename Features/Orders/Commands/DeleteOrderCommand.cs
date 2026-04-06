using MediatR;
using Microsoft.EntityFrameworkCore;
using WidgetsNet.Data;

namespace WidgetsNet.Features.Orders.Commands;

public record DeleteOrderCommand(Guid OrderId) : IRequest<bool>;

public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand, bool>
{
    private readonly AppDbContext _db;
    public DeleteOrderCommandHandler(AppDbContext db) => _db = db;

    public async Task<bool> Handle(DeleteOrderCommand request, CancellationToken ct)
    {
        var order = await _db.Orders
            .Include(o => o.OrderWidgets)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, ct);
        if (order is null) return false;

        // Remove child rows first so FK constraints are satisfied on real databases.
        // (The in-memory provider does not enforce FK constraints, but correctness matters.)
        _db.OrderWidgets.RemoveRange(order.OrderWidgets);
        _db.Orders.Remove(order);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
