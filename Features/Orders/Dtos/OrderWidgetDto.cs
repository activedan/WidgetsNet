namespace WidgetsNet.Features.Orders.Dtos;

public record OrderWidgetDto(Guid WidgetId, string WidgetName, int Quantity, decimal UnitPrice);
