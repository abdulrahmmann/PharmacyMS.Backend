using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyMS.Application.Features.DosageForms.Commands.CreateDosageForm;
using PharmacyMS.Application.Features.DosageForms.Commands.DeleteDosageForm;
using PharmacyMS.Application.Features.DosageForms.Commands.RestoreDosageForm;
using PharmacyMS.Application.Features.DosageForms.Commands.UpdateDosageForm;
using PharmacyMS.Application.Features.DosageForms.Queries.GetDeletedDosageForms;
using PharmacyMS.Application.Features.DosageForms.Queries.GetDosageForms;
using PharmacyMS.Domain.Common.Extensions;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Api.Controllers.DosageForms
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class DosageFormsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetDosageForms(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetDosageFormsQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetDeletedDosageForms")]
        public async Task<IActionResult> GetDeletedDosageForms(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetDeletedDosageFormsQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPost("CreateDosageForm")]
        public async Task<IActionResult> CreateDosageForm([FromBody] CreateDosageFormRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new CreateDosageFormCommand(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("UpdateDosageForm/{dosageFormId:int}")]
        public async Task<IActionResult> UpdateDosageForm(int dosageFormId, [FromBody] UpdateDosageFormRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new UpdateDosageFormCommand(dosageFormId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpDelete("DeleteDosageForm/{dosageFormId:int}")]
        public async Task<IActionResult> DeleteDosageForm(int dosageFormId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteDosageFormCommand(dosageFormId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("RestoreDosageForm/{dosageFormId:int}")]
        public async Task<IActionResult> RestoreDosageForm(int dosageFormId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new RestoreDosageFormCommand(dosageFormId), cancellationToken);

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
