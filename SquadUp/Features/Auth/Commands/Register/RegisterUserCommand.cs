using MediatR;

namespace SquadUp.Features.Auth.Commands.Register
{
    public record RegisterResponse(bool Success, string Message, IEnumerable<string>? Errors = null);
    public record RegisterUserCommand(string Username,string Email,string Password) : IRequest<RegisterResponse>;
}
