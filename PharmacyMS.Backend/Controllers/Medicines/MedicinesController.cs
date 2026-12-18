using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyMS.Application.Features.Medicines.Commands.CreateMedicine;
using PharmacyMS.Application.Features.Medicines.Commands.DeleteMedicine;
using PharmacyMS.Application.Features.Medicines.Commands.RestoreMedicine;
using PharmacyMS.Application.Features.Medicines.Commands.UpdateMedicine;
using PharmacyMS.Application.Features.Medicines.Queries.GetDeletedMedicines;
using PharmacyMS.Application.Features.Medicines.Queries.GetMedicineById;
using PharmacyMS.Application.Features.Medicines.Queries.GetMedicines;
using PharmacyMS.Application.Features.Medicines.Queries.GetMedicinesLookup;
using PharmacyMS.Domain.Common.Extensions;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Api.Controllers.Medicines
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class MedicinesController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetMedicines([FromQuery] GetMedicinesRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetMedicinesQuery(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetMedicinesLookup")]
        public async Task<IActionResult> GetMedicinesLookup([FromQuery] GetMedicinesLookupRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetMedicinesLookupQuery(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetMedicineById/{medicineId:int}")]
        public async Task<IActionResult> GetMedicineById(int medicineId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetMedicineByIdQuery(medicineId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetDeletedMedicines")]
        public async Task<IActionResult> GetDeletedMedicines([FromQuery] GetDeletedMedicinesRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetDeletedMedicinesQuery(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPost("CreateMedicine")]
        public async Task<IActionResult> CreateMedicine([FromBody] CreateMedicineRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new CreateMedicineCommand(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("UpdateMedicine/{medicineId:int}")]
        public async Task<IActionResult> UpdateMedicine(int medicineId, [FromBody] UpdateMedicineRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new UpdateMedicineCommand(medicineId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpDelete("DeleteMedicine/{medicineId:int}")]
        public async Task<IActionResult> DeleteMedicine(int medicineId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteMedicineCommand(medicineId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("RestoreMedicine/{medicineId:int}")]
        public async Task<IActionResult> RestoreMedicine(int medicineId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new RestoreMedicineCommand(medicineId), cancellationToken);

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
