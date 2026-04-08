using MediatR;

namespace SquadUp.Features.Auth.Commands.Login
{
    public record LoginResponse(bool Success, string? Token, string? Message);
    public record LoginUserCommand(string Email,string Password) : IRequest<LoginResponse>;
}
