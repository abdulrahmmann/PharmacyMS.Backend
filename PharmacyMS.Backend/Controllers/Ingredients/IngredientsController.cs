using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacyMS.Application.Features.Ingredients.Commands.CreateIngredient;
using PharmacyMS.Application.Features.Ingredients.Commands.DeleteIngredient;
using PharmacyMS.Application.Features.Ingredients.Commands.RestoreIngredient;
using PharmacyMS.Application.Features.Ingredients.Commands.UpdateIngredient;
using PharmacyMS.Application.Features.Ingredients.Queries.GetDeletedIngredients;
using PharmacyMS.Application.Features.Ingredients.Queries.GetIngredients;
using PharmacyMS.Domain.Common.Extensions;
using PharmacyMS.Domain.Common.Results;

namespace PharmacyMS.Api.Controllers.Ingredients
{
    [Route("api/[controller]")]
    [ApiVersion("1.0")]
    [ApiController]
    [Authorize]
    public class IngredientsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetIngredients(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetIngredientsQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpGet("GetDeletedIngredients")]
        public async Task<IActionResult> GetDeletedIngredients(CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetDeletedIngredientsQuery(), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPost("CreateIngredient")]
        public async Task<IActionResult> CreateIngredient([FromBody] CreateIngredientRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new CreateIngredientCommand(request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("UpdateIngredient/{ingredientId:int}")]
        public async Task<IActionResult> UpdateIngredient(int ingredientId, [FromBody] UpdateIngredientRequest request, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new UpdateIngredientCommand(ingredientId, request), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpDelete("DeleteIngredient/{ingredientId:int}")]
        public async Task<IActionResult> DeleteIngredient(int ingredientId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new DeleteIngredientCommand(ingredientId), cancellationToken);

            if (!result.IsSuccess)
                return HandleFailure(result);

            return Ok(result);
        }

        [HttpPut("RestoreIngredient/{ingredientId:int}")]
        public async Task<IActionResult> RestoreIngredient(int ingredientId, CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new RestoreIngredientCommand(ingredientId), cancellationToken);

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
