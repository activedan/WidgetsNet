namespace WidgetsNet.Domain;

public class Order
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public ICollection<OrderWidget> OrderWidgets { get; set; } = new List<OrderWidget>();
}
