using FlightBookingApi.Models;

namespace FlightBookingApi.Services;

public interface INotificationService
{
    Task SendBookingConfirmationAsync(Booking booking);
    Task SendCancellationNotificationAsync(Booking booking);
}

public class NotificationService : INotificationService
{
    public async Task SendBookingConfirmationAsync(Booking booking)
    {
        // Simulate email/SMS notification
        await Task.Delay(100);
        Console.WriteLine($"✈️ Booking Confirmation sent to {booking.PassengerEmail}");
        Console.WriteLine($"   Reference: {booking.BookingReference}");
        Console.WriteLine($"   Flight: {booking.Flight?.FlightNumber} from {booking.Flight?.Origin} to {booking.Flight?.Destination}");
        Console.WriteLine($"   Departure: {booking.Flight?.DepartureTime:yyyy-MM-dd HH:mm}");
    }

    public async Task SendCancellationNotificationAsync(Booking booking)
    {
        // Simulate email/SMS notification
        await Task.Delay(100);
        Console.WriteLine($"❌ Cancellation Notice sent to {booking.PassengerEmail}");
        Console.WriteLine($"   Reference: {booking.BookingReference} has been cancelled");
    }
}