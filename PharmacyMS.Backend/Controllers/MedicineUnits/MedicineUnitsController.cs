using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyMS.Application.Features.MedicineUnits.Commands.CreateMedicineUnit;
using PharmacyMS.Application.Features.MedicineUnits.Commands.DeleteMedicineUnit;
using PharmacyMS.Application.Features.MedicineUnits.Commands.RestoreMedicineUnit;
using PharmacyMS.Application.Features.MedicineUnits.Commands.UpdateMedicineUnit;
using PharmacyMS.Application.Features.MedicineUnits.Queries.GetDeletedMedicineUnits;
using PharmacyMS.Application.Features.MedicineUnits.Queries.GetMedicineUnits;
using PharmacyMS.Domain.Common.Extensions;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Api.Controllers.MedicineUnits
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class MedicineUnitsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetMedicineUnits(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetMedicineUnitsQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetDeletedMedicineUnits")]
        public async Task<IActionResult> GetDeletedMedicineUnits(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetDeletedMedicineUnitsQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPost("CreateMedicineUnit")]
        public async Task<IActionResult> CreateMedicineUnit([FromBody] CreateMedicineUnitRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new CreateMedicineUnitCommand(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("UpdateMedicineUnit/{medicineUnitId:int}")]
        public async Task<IActionResult> UpdateMedicineUnit(int medicineUnitId, [FromBody] UpdateMedicineUnitRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new UpdateMedicineUnitCommand(medicineUnitId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpDelete("DeleteMedicineUnit/{medicineUnitId:int}")]
        public async Task<IActionResult> DeleteMedicineUnit(int medicineUnitId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteMedicineUnitCommand(medicineUnitId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("RestoreMedicineUnit/{medicineUnitId:int}")]
        public async Task<IActionResult> RestoreMedicineUnit(int medicineUnitId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new RestoreMedicineUnitCommand(medicineUnitId), cancellationToken);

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
