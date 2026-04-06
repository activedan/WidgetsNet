using WidgetsNet.Domain;

namespace WidgetsNet.Data;

public static class DataSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Idempotent guard — safe to call on every startup.
        // With the in-memory provider the DB is always empty at startup,
        // but this protects correctness if you later switch to a persistent provider.
        if (db.Users.Any()) return;

        var alice = new User { Id = Guid.NewGuid(), Name = "Alice", Email = "alice@example.com" };
        var bob   = new User { Id = Guid.NewGuid(), Name = "Bob",   Email = "bob@example.com"   };

        var gizmo    = new Widget { Id = Guid.NewGuid(), Name = "Gizmo",     Description = "A small gizmo",      Price = 9.99m  };
        var gadget   = new Widget { Id = Guid.NewGuid(), Name = "Gadget",    Description = "A handy gadget",     Price = 24.99m };
        var doohickey = new Widget { Id = Guid.NewGuid(), Name = "Doohickey", Description = "A mysterious thing", Price = 4.49m  };

        var order1 = new Order { Id = Guid.NewGuid(), UserId = alice.Id, CreatedAt = DateTime.UtcNow };
        var order2 = new Order { Id = Guid.NewGuid(), UserId = bob.Id,   CreatedAt = DateTime.UtcNow };

        db.Users.AddRange(alice, bob);
        db.Widgets.AddRange(gizmo, gadget, doohickey);
        db.Orders.AddRange(order1, order2);
        db.OrderWidgets.AddRange(
            new OrderWidget { OrderId = order1.Id, WidgetId = gizmo.Id,     Quantity = 2 },
            new OrderWidget { OrderId = order1.Id, WidgetId = gadget.Id,    Quantity = 1 },
            new OrderWidget { OrderId = order2.Id, WidgetId = gadget.Id,    Quantity = 3 },
            new OrderWidget { OrderId = order2.Id, WidgetId = doohickey.Id, Quantity = 1 }
        );

        db.SaveChanges();
    }
}
