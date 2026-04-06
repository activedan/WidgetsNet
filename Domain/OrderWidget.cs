namespace WidgetsNet.Domain;

// Explicit join entity for the Order ↔ Widget many-to-many.
// Using an explicit join (rather than EF's implicit skip-navigation) keeps
// the relationship visible and lets us store a payload column (Quantity).
public class OrderWidget
{
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public Guid WidgetId { get; set; }
    public Widget Widget { get; set; } = null!;
    public int Quantity { get; set; }
}
