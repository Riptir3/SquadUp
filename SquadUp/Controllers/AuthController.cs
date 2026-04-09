using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SquadUp.Extensions;
using SquadUp.Features.Auth.Commands.Login;
using SquadUp.Features.Auth.Commands.Register;

namespace SquadUp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserCommand command)
        {
            var response = await _mediator.Send(command);

            if (!response.Success)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
        {
            var res = await _mediator.Send(command);
            if (!res.Success) return Unauthorized(res);

            Response.AppendAuthCookie(res.Token!);
            return Ok(new
            {
                username = res.Username
            });
        }
    }
}
