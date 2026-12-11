using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PharmacyMS.Application.Features.Authentication.Commands.Login;
using PharmacyMS.Application.Features.Authentication.RateLimitPolicies;
using PharmacyMS.Domain.Common.Extensions;

namespace PharmacyMS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class AuthenticationController(IMediator mediator) : ControllerBase
    {
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.Login)]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await mediator.Send(new LoginCommand(request));

            if (!result.IsSuccess)
                return StatusCode(result.Errors[0].Type.GetErrorCode(), result);

            return Ok(result);
        }
    }
}
