using MediatR;
using Microsoft.EntityFrameworkCore;
using WidgetsNet.Data;
using WidgetsNet.Features.Users.Dtos;

namespace WidgetsNet.Features.Users.Queries;

public record GetUsersQuery() : IRequest<IReadOnlyList<UserDto>>;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, IReadOnlyList<UserDto>>
{
    private readonly AppDbContext _db;
    public GetUsersQueryHandler(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<UserDto>> Handle(GetUsersQuery request, CancellationToken ct)
        => await _db.Users
            .Select(u => new UserDto(u.Id, u.Name, u.Email, u.Orders.Count))
            .ToListAsync(ct);
}
