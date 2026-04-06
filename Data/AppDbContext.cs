using Microsoft.EntityFrameworkCore;
using WidgetsNet.Domain;

namespace WidgetsNet.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Widget> Widgets => Set<Widget>();
    public DbSet<OrderWidget> OrderWidgets => Set<OrderWidget>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // OrderWidget has a composite PK — data annotations cannot express this,
        // so it must be configured in Fluent API.
        modelBuilder.Entity<OrderWidget>()
            .HasKey(ow => new { ow.OrderId, ow.WidgetId });

        modelBuilder.Entity<OrderWidget>()
            .HasOne(ow => ow.Order)
            .WithMany(o => o.OrderWidgets)
            .HasForeignKey(ow => ow.OrderId);

        modelBuilder.Entity<OrderWidget>()
            .HasOne(ow => ow.Widget)
            .WithMany(w => w.OrderWidgets)
            .HasForeignKey(ow => ow.WidgetId);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId);

        // Explicit precision — good habit even on the in-memory provider,
        // ensures the schema intention is clear if you later swap to a real DB.
        modelBuilder.Entity<Widget>()
            .Property(w => w.Price)
            .HasPrecision(18, 2);
    }
}
