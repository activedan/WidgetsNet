namespace WidgetsNet.Features.Orders.Dtos;

public record OrderDto(
    Guid Id,
    Guid UserId,
    string UserName,
    DateTime CreatedAt,
    IReadOnlyList<OrderWidgetDto> Widgets);
