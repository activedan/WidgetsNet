namespace WidgetsNet.Features.Orders.Dtos;

public record UpdateOrderWidgetRequest(Guid WidgetId, int Quantity);

public record UpdateOrderRequest(IList<UpdateOrderWidgetRequest> Widgets);
