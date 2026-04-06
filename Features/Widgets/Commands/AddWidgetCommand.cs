using MediatR;
using WidgetsNet.Data;
using WidgetsNet.Domain;
using WidgetsNet.Features.Widgets.Dtos;

namespace WidgetsNet.Features.Widgets.Commands;

public record AddWidgetCommand(string Name, string Description, decimal Price) : IRequest<WidgetDto>;

public class AddWidgetCommandHandler : IRequestHandler<AddWidgetCommand, WidgetDto>
{
    private readonly AppDbContext _db;
    public AddWidgetCommandHandler(AppDbContext db) => _db = db;

    public async Task<WidgetDto> Handle(AddWidgetCommand request, CancellationToken ct)
    {
        var widget = new Widget
        {
            Id          = Guid.NewGuid(),
            Name        = request.Name,
            Description = request.Description,
            Price       = request.Price
        };
        _db.Widgets.Add(widget);
        await _db.SaveChangesAsync(ct);
        return new WidgetDto(widget.Id, widget.Name, widget.Description, widget.Price);
    }
}
