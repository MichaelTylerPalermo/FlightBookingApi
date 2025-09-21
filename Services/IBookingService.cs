using FlightBookingApi.Models;

namespace FlightBookingApi.Services;

public interface IBookingService
{
    Task<Booking> CreateBookingAsync(int flightId, string passengerName, string passengerEmail, string passengerPhone);
    Task<Booking?> GetBookingAsync(string bookingReference);
    Task<bool> CancelBookingAsync(string bookingReference);
}

public class BookingService : IBookingService
{
    private readonly List<Booking> _bookings = new();
    private readonly IFlightService _flightService;
    private readonly INotificationService _notificationService;

    public BookingService(IFlightService flightService, INotificationService notificationService)
    {
        _flightService = flightService;
        _notificationService = notificationService;
    }

    public async Task<Booking> CreateBookingAsync(int flightId, string passengerName, string passengerEmail, string passengerPhone)
    {
        var flight = await _flightService.GetFlightByIdAsync(flightId);
        if (flight == null || flight.AvailableSeats <= 0)
            throw new InvalidOperationException("Flight not available");

        var booking = new Booking
        {
            Id = _bookings.Count + 1,
            BookingReference = GenerateBookingReference(),
            FlightId = flightId,
            Flight = flight,
            PassengerName = passengerName,
            PassengerEmail = passengerEmail,
            PassengerPhone = passengerPhone,
            BookingDate = DateTime.Now,
            Status = BookingStatus.Confirmed,
            TotalPrice = flight.Price
        };

        _bookings.Add(booking);
        flight.AvailableSeats--;

        await _notificationService.SendBookingConfirmationAsync(booking);
        return booking;
    }

    public async Task<Booking?> GetBookingAsync(string bookingReference)
    {
        return await Task.FromResult(_bookings.FirstOrDefault(b => b.BookingReference == bookingReference));
    }

    public async Task<bool> CancelBookingAsync(string bookingReference)
    {
        var booking = _bookings.FirstOrDefault(b => b.BookingReference == bookingReference);
        if (booking == null) return false;

        booking.Status = BookingStatus.Cancelled;
        if (booking.Flight != null)
            booking.Flight.AvailableSeats++;

        await _notificationService.SendCancellationNotificationAsync(booking);
        return true;
    }

    private string GenerateBookingReference()
    {
        return $"BK{DateTime.Now:yyyyMMdd}{Random.Shared.Next(1000, 9999)}";
    }
}