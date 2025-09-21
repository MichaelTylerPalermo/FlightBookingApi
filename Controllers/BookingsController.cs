using Microsoft.AspNetCore.Mvc;
using FlightBookingApi.Models;
using FlightBookingApi.Services;

namespace FlightBookingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpPost]
    public async Task<ActionResult<Booking>> CreateBooking([FromBody] CreateBookingRequest request)
    {
        try
        {
            var booking = await _bookingService.CreateBookingAsync(
                request.FlightId,
                request.PassengerName,
                request.PassengerEmail,
                request.PassengerPhone);

            return CreatedAtAction(nameof(GetBooking), new { reference = booking.BookingReference }, booking);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{reference}")]
    public async Task<ActionResult<Booking>> GetBooking(string reference)
    {
        var booking = await _bookingService.GetBookingAsync(reference);
        if (booking == null)
            return NotFound();

        return Ok(booking);
    }

    [HttpDelete("{reference}")]
    public async Task<ActionResult> CancelBooking(string reference)
    {
        var success = await _bookingService.CancelBookingAsync(reference);
        if (!success)
            return NotFound();

        return NoContent();
    }
}

public class CreateBookingRequest
{
    public int FlightId { get; set; }
    public string PassengerName { get; set; } = string.Empty;
    public string PassengerEmail { get; set; } = string.Empty;
    public string PassengerPhone { get; set; } = string.Empty;
}