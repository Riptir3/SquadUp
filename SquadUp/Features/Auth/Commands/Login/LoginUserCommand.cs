using MediatR;

namespace SquadUp.Features.Auth.Commands.Login
{
    public record LoginResponse(bool Success, string? Message, string? Token = null, string Username = null);
    public record LoginUserCommand(string Email,string Password) : IRequest<LoginResponse>;
}
