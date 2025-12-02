using DemoCompanion.Api.Services.Vehicle;
using DemoCompanion.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace DemoCompanion.Api.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class VehicleController(IVehicleService vehicleService) : ControllerBase

    {
        [HttpGet("GetAllVehicles/{userId:int}")]
        public async Task<IActionResult> GetAllVehicles(int userId)
        {
            var response = await vehicleService.GetAllVehicles(userId);

            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [HttpGet("GetVehicle/{vehicleId:int}")]
        public async Task<IActionResult> GetVehicle(int vehicleId)
        {
            var response = await vehicleService.GetVehicle(vehicleId);

            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [HttpPost("CreateVehicle/{userId:int}")]
        public async Task<IActionResult> CreateVehicle([FromRoute] int userId, [FromBody] VehicleDto vehicleDto)
        {
            var response = await vehicleService.CreateVehicleAsync(userId, vehicleDto);
            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [HttpPatch("UpdateVehicle/{vehicleId:int}")]
        public async Task<IActionResult> UpdateVehicle(int vehicleId, [FromBody] VehicleDto vehicleDto)

        {
            var response = await vehicleService.UpdateVehicleAsync(vehicleId, vehicleDto);
            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [HttpGet("GetOnlineVehicle/{userId:int}")]
        public async Task<IActionResult> GetOnlineVehicleAsync(int userId)
        {
            var response = await vehicleService.GetOnlineVehicleAsync(userId);

            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

    }
}
