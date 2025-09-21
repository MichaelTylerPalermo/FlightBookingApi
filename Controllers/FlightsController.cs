using Microsoft.AspNetCore.Mvc;
using FlightBookingApi.Models;
using FlightBookingApi.Services;

namespace FlightBookingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightsController : ControllerBase
{
    private readonly IFlightService _flightService;

    public FlightsController(IFlightService flightService)
    {
        _flightService = flightService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Flight>>> GetAllFlights()
    {
        var flights = await _flightService.GetAllFlightsAsync();
        return Ok(flights);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<Flight>>> SearchFlights(
        [FromQuery] string origin,
        [FromQuery] string destination,
        [FromQuery] DateTime departureDate)
    {
        if (string.IsNullOrEmpty(origin) || string.IsNullOrEmpty(destination))
            return BadRequest("Origin and destination are required");

        var flights = await _flightService.SearchFlightsAsync(origin, destination);
        // var flights = await _flightService.SearchFlightsAsync(origin, destination, departureDate);

        return Ok(flights);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Flight>> GetFlight(int id)
    {
        var flight = await _flightService.GetFlightByIdAsync(id);
        if (flight == null)
            return NotFound();

        return Ok(flight);
    }
}