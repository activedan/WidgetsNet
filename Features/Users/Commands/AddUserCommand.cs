using MediatR;
using WidgetsNet.Data;
using WidgetsNet.Domain;
using WidgetsNet.Features.Users.Dtos;

namespace WidgetsNet.Features.Users.Commands;

public record AddUserCommand(string Name, string Email) : IRequest<UserDto>;

public class AddUserCommandHandler : IRequestHandler<AddUserCommand, UserDto>
{
    private readonly AppDbContext _db;
    public AddUserCommandHandler(AppDbContext db) => _db = db;

    public async Task<UserDto> Handle(AddUserCommand request, CancellationToken ct)
    {
        var user = new User
        {
            Id    = Guid.NewGuid(),
            Name  = request.Name,
            Email = request.Email
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
        return new UserDto(user.Id, user.Name, user.Email, 0);
    }
}
