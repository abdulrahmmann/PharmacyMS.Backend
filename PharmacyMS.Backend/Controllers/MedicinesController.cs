using Mediator;
using Microsoft.AspNetCore.Mvc;
using PharmacyMS.Application.Features.Medicines.Commands.CreateMedicine;

namespace PharmacyMS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicinesController(IMediator mediator) : ControllerBase
    {
        [HttpPost("create-medicine")]
        public async Task<IActionResult> CreateMedicine([FromBody] CreateMedicineRequest request)
        {
            var result = await mediator.Send(new CreateMedicineCommand(request));
            return Ok(result);
        }
    }
}