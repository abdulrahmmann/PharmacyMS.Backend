using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyMS.Application.Features.Users.Commands.BulkChangeUserActivation;
using PharmacyMS.Application.Features.Users.Commands.BulkChangeUserLockout;
using PharmacyMS.Application.Features.Users.Commands.BulkDeleteUsers;
using PharmacyMS.Application.Features.Users.Commands.BulkRestoreUsers;
using PharmacyMS.Application.Features.Users.Commands.ChangeUserActivation;
using PharmacyMS.Application.Features.Users.Commands.ChangeUserLockout;
using PharmacyMS.Application.Features.Users.Commands.CreateUser;
using PharmacyMS.Application.Features.Users.Commands.DeleteUser;
using PharmacyMS.Application.Features.Users.Commands.RestoreUser;
using PharmacyMS.Application.Features.Users.Commands.UpdateUser;
using PharmacyMS.Application.Features.Users.Common;
using PharmacyMS.Application.Features.Users.Queries.GetCurrentUser;
using PharmacyMS.Application.Features.Users.Queries.GetDeletedUsers;
using PharmacyMS.Application.Features.Users.Queries.GetLockedUsers;
using PharmacyMS.Application.Features.Users.Queries.GetUserById;
using PharmacyMS.Application.Features.Users.Queries.GetUsers;
using PharmacyMS.Application.Features.Users.Queries.GetUsersByBranch;
using PharmacyMS.Domain.Common.Extensions;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Api.Controllers.Users
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class UsersController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetUsers([FromQuery] GetUsersRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetUsersQuery(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetUserById/{id:int}")]
        public async Task<IActionResult> GetUserById(int id, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetUserByIdQuery(id), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetUsersByBranch/{branchId:int}")]
        public async Task<IActionResult> GetUsersByBranch(int branchId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetUsersByBranchQuery(branchId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetDeletedUsers")]
        public async Task<IActionResult> GetDeletedUsers([FromQuery] GetDeletedUsersRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetDeletedUsersQuery(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetLockedUsers")]
        public async Task<IActionResult> GetLockedUsers([FromQuery] GetLockedUsersRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetLockedUsersQuery(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetCurrentUserQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPost("CreateUser/{branchId:int}")]
        public async Task<IActionResult> CreateUser(int branchId, [FromBody] CreateUserRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new CreateUserCommand(branchId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("UpdateUser/{userId:int}")]
        public async Task<IActionResult> UpdateUser(int userId, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new UpdateUserCommand(userId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpDelete("DeleteUser/{userId:int}")]
        public async Task<IActionResult> DeleteUser(int userId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteUserCommand(userId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("RestoreUser/{userId:int}")]
        public async Task<IActionResult> RestoreUser(int userId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new RestoreUserCommand(userId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("ActivateUser/{userId:int}")]
        public async Task<IActionResult> ActivateUser(int userId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new ChangeUserActivationCommand(userId, Activate: true), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("DeactivateUser/{userId:int}")]
        public async Task<IActionResult> DeactivateUser(int userId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new ChangeUserActivationCommand(userId, Activate: false), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("LockUser/{userId:int}")]
        public async Task<IActionResult> LockUser(int userId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new ChangeUserLockoutCommand(userId, Lock: true), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("UnlockUser/{userId:int}")]
        public async Task<IActionResult> UnlockUser(int userId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new ChangeUserLockoutCommand(userId, Lock: false), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("BulkActivateUsers")]
        public async Task<IActionResult> BulkActivateUsers([FromBody] BulkUserIdsRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new BulkChangeUserActivationCommand(request, Activate: true), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("BulkDeactivateUsers")]
        public async Task<IActionResult> BulkDeactivateUsers([FromBody] BulkUserIdsRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new BulkChangeUserActivationCommand(request, Activate: false), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPost("BulkDeleteUsers")]
        public async Task<IActionResult> BulkDeleteUsers([FromBody] BulkUserIdsRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new BulkDeleteUsersCommand(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("BulkRestoreUsers")]
        public async Task<IActionResult> BulkRestoreUsers([FromBody] BulkUserIdsRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new BulkRestoreUsersCommand(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("BulkLockUsers")]
        public async Task<IActionResult> BulkLockUsers([FromBody] BulkUserIdsRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new BulkChangeUserLockoutCommand(request, Lock: true), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("BulkUnlockUsers")]
        public async Task<IActionResult> BulkUnlockUsers([FromBody] BulkUserIdsRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new BulkChangeUserLockoutCommand(request, Lock: false), cancellationToken);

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
