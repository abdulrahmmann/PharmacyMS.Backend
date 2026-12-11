using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PharmacyMS.Application.Features.Authentication.Commands.Login;
using PharmacyMS.Application.Features.Authentication.Commands.Register;
using PharmacyMS.Application.Features.Authentication.RateLimitPolicies;
using PharmacyMS.Application.Features.Users.Queries.GetUsers;
using PharmacyMS.Domain.Common.Extensions;
using PharmacyMS.Domain.Common.Results;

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

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new RegisterCommand(request), cancellationToken);

            if (!result.IsSuccess)
                return StatusCode(result.Errors[0].Type.GetErrorCode(), result);

            return StatusCode(StatusCodes.Status201Created, result);
        }

        [HttpGet("GetUsers/{request.BranchId}")]
        public async Task<IActionResult> GetUsers([FromQuery] GetUsersRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetUsersQuery(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }




        #region Private Methods
        private IActionResult HandleFailure(ServiceOperationResult result)
        {
            var statusCode = result.Errors[0].Type.GetErrorCode();

            if (statusCode == StatusCodes.Status204NoContent)
                return NoContent();

            return StatusCode(statusCode, result);
        }
        #endregion
    }
}