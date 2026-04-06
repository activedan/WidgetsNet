using MediatR;
using Microsoft.EntityFrameworkCore;
using WidgetsNet.Data;
using WidgetsNet.Features.Users.Dtos;

namespace WidgetsNet.Features.Users.Queries;

public record GetUserQuery(Guid UserId) : IRequest<UserDto?>;

public class GetUserQueryHandler : IRequestHandler<GetUserQuery, UserDto?>
{
    private readonly AppDbContext _db;
    public GetUserQueryHandler(AppDbContext db) => _db = db;

    public async Task<UserDto?> Handle(GetUserQuery request, CancellationToken ct)
        => await _db.Users
            .Where(u => u.Id == request.UserId)
            .Select(u => new UserDto(u.Id, u.Name, u.Email, u.Orders.Count))
            .FirstOrDefaultAsync(ct);
}
