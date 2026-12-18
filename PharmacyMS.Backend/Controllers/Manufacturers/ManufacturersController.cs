using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyMS.Application.Features.Manufacturers.Commands.CreateManufacturer;
using PharmacyMS.Application.Features.Manufacturers.Commands.DeleteManufacturer;
using PharmacyMS.Application.Features.Manufacturers.Commands.RestoreManufacturer;
using PharmacyMS.Application.Features.Manufacturers.Commands.UpdateManufacturer;
using PharmacyMS.Application.Features.Manufacturers.Queries.GetDeletedManufacturers;
using PharmacyMS.Application.Features.Manufacturers.Queries.GetManufacturers;
using PharmacyMS.Domain.Common.Extensions;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Api.Controllers.Manufacturers
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class ManufacturersController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetManufacturers(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetManufacturersQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetDeletedManufacturers")]
        public async Task<IActionResult> GetDeletedManufacturers(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetDeletedManufacturersQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPost("CreateManufacturer")]
        public async Task<IActionResult> CreateManufacturer([FromBody] CreateManufacturerRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new CreateManufacturerCommand(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("UpdateManufacturer/{manufacturerId:int}")]
        public async Task<IActionResult> UpdateManufacturer(int manufacturerId, [FromBody] UpdateManufacturerRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new UpdateManufacturerCommand(manufacturerId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpDelete("DeleteManufacturer/{manufacturerId:int}")]
        public async Task<IActionResult> DeleteManufacturer(int manufacturerId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteManufacturerCommand(manufacturerId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("RestoreManufacturer/{manufacturerId:int}")]
        public async Task<IActionResult> RestoreManufacturer(int manufacturerId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new RestoreManufacturerCommand(manufacturerId), cancellationToken);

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
