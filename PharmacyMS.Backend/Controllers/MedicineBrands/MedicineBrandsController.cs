using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyMS.Application.Features.MedicineBrands.Commands.CreateMedicineBrand;
using PharmacyMS.Application.Features.MedicineBrands.Commands.DeleteMedicineBrand;
using PharmacyMS.Application.Features.MedicineBrands.Commands.RestoreMedicineBrand;
using PharmacyMS.Application.Features.MedicineBrands.Commands.UpdateMedicineBrand;
using PharmacyMS.Application.Features.MedicineBrands.Queries.GetDeletedMedicineBrands;
using PharmacyMS.Application.Features.MedicineBrands.Queries.GetMedicineBrands;
using PharmacyMS.Domain.Common.Extensions;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Api.Controllers.MedicineBrands
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class MedicineBrandsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetMedicineBrands(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetMedicineBrandsQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetDeletedMedicineBrands")]
        public async Task<IActionResult> GetDeletedMedicineBrands(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetDeletedMedicineBrandsQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPost("CreateMedicineBrand")]
        public async Task<IActionResult> CreateMedicineBrand([FromBody] CreateMedicineBrandRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new CreateMedicineBrandCommand(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("UpdateMedicineBrand/{medicineBrandId:int}")]
        public async Task<IActionResult> UpdateMedicineBrand(int medicineBrandId, [FromBody] UpdateMedicineBrandRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new UpdateMedicineBrandCommand(medicineBrandId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpDelete("DeleteMedicineBrand/{medicineBrandId:int}")]
        public async Task<IActionResult> DeleteMedicineBrand(int medicineBrandId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteMedicineBrandCommand(medicineBrandId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("RestoreMedicineBrand/{medicineBrandId:int}")]
        public async Task<IActionResult> RestoreMedicineBrand(int medicineBrandId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new RestoreMedicineBrandCommand(medicineBrandId), cancellationToken);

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
