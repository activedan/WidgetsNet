using Microsoft.EntityFrameworkCore;
using WidgetsNet.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core — in-memory database (no connection string required, great for exercises/demos)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("WidgetsNetDb"));

// MediatR — scans this assembly and auto-registers every IRequestHandler<,> it finds.
// No manual registration needed; just drop a new handler file in Features/ and it works.
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblyContaining<Program>());

var app = builder.Build();

// Seed sample data on every startup.
// A scoped DI scope is required because AppDbContext is Scoped lifetime by default.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DataSeeder.Seed(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
