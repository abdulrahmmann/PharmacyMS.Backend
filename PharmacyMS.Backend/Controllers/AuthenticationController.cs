using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PharmacyMS.Application.Features.Authentication.Commands.Login;

namespace PharmacyMS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    public class AuthenticationController(IMediator mediator) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await mediator.Send(new LoginCommand(request));
            return Ok(result);
        }
    }
}