namespace WidgetsNet.Domain;

public class Widget
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public ICollection<OrderWidget> OrderWidgets { get; set; } = new List<OrderWidget>();
}
