using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyMS.Application.Features.Branches.Commands.AssignBranchManager;
using PharmacyMS.Application.Features.Branches.Commands.ChangeBranchStatus;
using PharmacyMS.Application.Features.Branches.Commands.CreateBranch;
using PharmacyMS.Application.Features.Branches.Commands.DeleteBranch;
using PharmacyMS.Application.Features.Branches.Commands.RestoreBranch;
using PharmacyMS.Application.Features.Branches.Commands.UnassignBranchManager;
using PharmacyMS.Application.Features.Branches.Commands.UpdateBranch;
using PharmacyMS.Application.Features.Branches.Queries.GetBranchById;
using PharmacyMS.Application.Features.Branches.Queries.GetBranches;
using PharmacyMS.Application.Features.Branches.Queries.GetBranchesLookup;
using PharmacyMS.Application.Features.Branches.Queries.GetDeletedBranches;
using PharmacyMS.Domain.Common.Extensions;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Api.Controllers.Branches
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class BranchesController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetBranches(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetBranchesQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetBranchesLookup")]
        public async Task<IActionResult> GetBranchesLookup(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetBranchesLookupQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetBranchById/{branchId:int}")]
        public async Task<IActionResult> GetBranchById(int branchId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetBranchByIdQuery(branchId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetDeletedBranches")]
        public async Task<IActionResult> GetDeletedBranches(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetDeletedBranchesQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPost("CreateBranch")]
        public async Task<IActionResult> CreateBranch([FromBody] CreateBranchRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new CreateBranchCommand(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("UpdateBranch/{branchId:int}")]
        public async Task<IActionResult> UpdateBranch(int branchId, [FromBody] UpdateBranchRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new UpdateBranchCommand(branchId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpDelete("DeleteBranch/{branchId:int}")]
        public async Task<IActionResult> DeleteBranch(int branchId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteBranchCommand(branchId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("RestoreBranch/{branchId:int}")]
        public async Task<IActionResult> RestoreBranch(int branchId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new RestoreBranchCommand(branchId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("AssignBranchManager/{branchId:int}")]
        public async Task<IActionResult> AssignBranchManager(int branchId, [FromBody] AssignBranchManagerRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new AssignBranchManagerCommand(branchId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("UnassignBranchManager/{branchId:int}")]
        public async Task<IActionResult> UnassignBranchManager(int branchId, [FromBody] UnassignBranchManagerRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new UnassignBranchManagerCommand(branchId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("ChangeBranchStatus/{branchId:int}")]
        public async Task<IActionResult> ChangeBranchStatus(int branchId, [FromBody] ChangeBranchStatusRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new ChangeBranchStatusCommand(branchId, request), cancellationToken);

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
