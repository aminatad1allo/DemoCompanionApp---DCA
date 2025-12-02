using DemoCompanion.Api.Entities;
using DemoCompanion.Api.Services.Trip;
using DemoCompanion.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace DemoCompanion.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class TripController(ITripService tripService) : ControllerBase
{
    [HttpGet("GetAllTrips/{userId:int}")]
    public async Task<IActionResult> GetAllTrips(int userId)
    {
        var response = await tripService.GetAllTrips(userId);
        if (response.Success)
            return Ok(response);

        return BadRequest(response);
    }

    [HttpGet("GetTrip/{tripId:int}")]
    public async Task<ActionResult<Trip>> GetTrip(int tripId)
    {
        var trip = await tripService.GetTrip(tripId);

        return Ok(trip);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTrip([FromBody] TripDto tripDto)
    {
        var response = await tripService.CreateTripAsync(tripDto);
        if (response.Success)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpPatch("UpdateTrip/{TripId:int}")]
    public async Task<IActionResult> UpdateTrip(int tripId, [FromBody] TripDto tripDto)

    {
        var response = await tripService.UpdateTripAsync(tripId, tripDto);
        if (response.Success)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpPost("SimulateSendingTrip/{Tripid:int}")]
    public async Task<IActionResult> SimulateSendingTrip([FromRoute] int tripId)
    {
        var response = await tripService.SimulateSendingTripAsync(tripId);
        if (response.Success)
        {
            return Ok(response);
        }

        return BadRequest(response);
    }

    [HttpPatch("UpdateStatus/{Tripid:int}")]
    public async Task<IActionResult> UpdateStatus([FromRoute] int tripId, [FromBody] TripStatusDto tripStatus)
    {
        var response = await tripService.UpdateTripStatusAsync(tripId, tripStatus);
        if (!response.Success)
            return NotFound(response);

        return Ok(response);
    }

}