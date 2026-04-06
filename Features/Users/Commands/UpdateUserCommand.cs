using MediatR;
using Microsoft.EntityFrameworkCore;
using WidgetsNet.Data;
using WidgetsNet.Features.Users.Dtos;

namespace WidgetsNet.Features.Users.Commands;

public record UpdateUserCommand(Guid UserId, string Name, string Email) : IRequest<UserDto?>;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto?>
{
    private readonly AppDbContext _db;
    public UpdateUserCommandHandler(AppDbContext db) => _db = db;

    public async Task<UserDto?> Handle(UpdateUserCommand request, CancellationToken ct)
    {
        var user = await _db.Users.FindAsync(new object[] { request.UserId }, ct);
        if (user is null) return null;

        user.Name  = request.Name;
        user.Email = request.Email;
        await _db.SaveChangesAsync(ct);

        var orderCount = await _db.Orders.CountAsync(o => o.UserId == user.Id, ct);
        return new UserDto(user.Id, user.Name, user.Email, orderCount);
    }
}
