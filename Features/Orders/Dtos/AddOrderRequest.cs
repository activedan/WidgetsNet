namespace WidgetsNet.Features.Orders.Dtos;

public record AddOrderWidgetRequest(Guid WidgetId, int Quantity);

public record AddOrderRequest(Guid UserId, IList<AddOrderWidgetRequest> Widgets);
