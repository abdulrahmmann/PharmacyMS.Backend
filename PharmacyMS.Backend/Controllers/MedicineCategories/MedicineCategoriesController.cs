using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyMS.Application.Features.MedicineCategories.Commands.CreateMedicineCategory;
using PharmacyMS.Application.Features.MedicineCategories.Commands.DeleteMedicineCategory;
using PharmacyMS.Application.Features.MedicineCategories.Commands.RestoreMedicineCategory;
using PharmacyMS.Application.Features.MedicineCategories.Commands.UpdateMedicineCategory;
using PharmacyMS.Application.Features.MedicineCategories.Queries.GetDeletedMedicineCategories;
using PharmacyMS.Application.Features.MedicineCategories.Queries.GetMedicineCategories;
using PharmacyMS.Domain.Common.Extensions;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Api.Controllers.MedicineCategories
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class MedicineCategoriesController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetMedicineCategories(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetMedicineCategoriesQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetDeletedMedicineCategories")]
        public async Task<IActionResult> GetDeletedMedicineCategories(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetDeletedMedicineCategoriesQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPost("CreateMedicineCategory")]
        public async Task<IActionResult> CreateMedicineCategory([FromBody] CreateMedicineCategoryRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new CreateMedicineCategoryCommand(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("UpdateMedicineCategory/{medicineCategoryId:int}")]
        public async Task<IActionResult> UpdateMedicineCategory(int medicineCategoryId, [FromBody] UpdateMedicineCategoryRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new UpdateMedicineCategoryCommand(medicineCategoryId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpDelete("DeleteMedicineCategory/{medicineCategoryId:int}")]
        public async Task<IActionResult> DeleteMedicineCategory(int medicineCategoryId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteMedicineCategoryCommand(medicineCategoryId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("RestoreMedicineCategory/{medicineCategoryId:int}")]
        public async Task<IActionResult> RestoreMedicineCategory(int medicineCategoryId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new RestoreMedicineCategoryCommand(medicineCategoryId), cancellationToken);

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
