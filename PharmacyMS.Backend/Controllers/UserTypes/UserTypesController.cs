using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyMS.Application.Features.UserTypes.Commands.CreateUserType;
using PharmacyMS.Application.Features.UserTypes.Commands.DeleteUserType;
using PharmacyMS.Application.Features.UserTypes.Commands.RestoreUserType;
using PharmacyMS.Application.Features.UserTypes.Commands.UpdateUserType;
using PharmacyMS.Application.Features.UserTypes.Queries.GetDeletedUserTypes;
using PharmacyMS.Application.Features.UserTypes.Queries.GetUserTypes;
using PharmacyMS.Domain.Common.Extensions;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Api.Controllers.UserTypes
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class UserTypesController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetUserTypes(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetUserTypesQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetDeletedUserTypes")]
        public async Task<IActionResult> GetDeletedUserTypes(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetDeletedUserTypesQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPost("CreateUserType")]
        public async Task<IActionResult> CreateUserType([FromBody] CreateUserTypeRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new CreateUserTypeCommand(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("UpdateUserType/{userTypeId:int}")]
        public async Task<IActionResult> UpdateUserType(int userTypeId, [FromBody] UpdateUserTypeRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new UpdateUserTypeCommand(userTypeId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpDelete("DeleteUserType/{userTypeId:int}")]
        public async Task<IActionResult> DeleteUserType(int userTypeId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteUserTypeCommand(userTypeId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("RestoreUserType/{userTypeId:int}")]
        public async Task<IActionResult> RestoreUserType(int userTypeId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new RestoreUserTypeCommand(userTypeId), cancellationToken);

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
