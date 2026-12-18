using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyMS.Application.Features.MedicineTypes.Commands.CreateMedicineType;
using PharmacyMS.Application.Features.MedicineTypes.Commands.DeleteMedicineType;
using PharmacyMS.Application.Features.MedicineTypes.Commands.RestoreMedicineType;
using PharmacyMS.Application.Features.MedicineTypes.Commands.UpdateMedicineType;
using PharmacyMS.Application.Features.MedicineTypes.Queries.GetDeletedMedicineTypes;
using PharmacyMS.Application.Features.MedicineTypes.Queries.GetMedicineTypes;
using PharmacyMS.Domain.Common.Extensions;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Api.Controllers.MedicineTypes
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class MedicineTypesController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetMedicineTypes(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetMedicineTypesQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetDeletedMedicineTypes")]
        public async Task<IActionResult> GetDeletedMedicineTypes(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetDeletedMedicineTypesQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPost("CreateMedicineType")]
        public async Task<IActionResult> CreateMedicineType([FromBody] CreateMedicineTypeRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new CreateMedicineTypeCommand(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("UpdateMedicineType/{medicineTypeId:int}")]
        public async Task<IActionResult> UpdateMedicineType(int medicineTypeId, [FromBody] UpdateMedicineTypeRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new UpdateMedicineTypeCommand(medicineTypeId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpDelete("DeleteMedicineType/{medicineTypeId:int}")]
        public async Task<IActionResult> DeleteMedicineType(int medicineTypeId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteMedicineTypeCommand(medicineTypeId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("RestoreMedicineType/{medicineTypeId:int}")]
        public async Task<IActionResult> RestoreMedicineType(int medicineTypeId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new RestoreMedicineTypeCommand(medicineTypeId), cancellationToken);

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
