using FlightBookingApi.Models;

namespace FlightBookingApi.Services;

public interface IFlightService
{
    Task<List<Flight>> GetAllFlightsAsync();
    Task<List<Flight>> SearchFlightsAsync(string origin, string destination);
        // Task<List<Flight>> SearchFlightsAsync(string origin, string destination, DateTime departureDate);
    Task<Flight?> GetFlightByIdAsync(int id);
}

public class FlightService : IFlightService
{
    private readonly List<Flight> _flights;

    public FlightService()
    {
        _flights = new List<Flight>
        {
            new Flight { Id = 1, FlightNumber = "AA101", Origin = "NYC", Destination = "LAX", DepartureTime = DateTime.Now.AddDays(1), ArrivalTime = DateTime.Now.AddDays(1).AddHours(6), Price = 299.99m, AvailableSeats = 150, Airline = "American Airlines" },
            new Flight { Id = 2, FlightNumber = "UA202", Origin = "NYC", Destination = "CHI", DepartureTime = DateTime.Now.AddDays(2), ArrivalTime = DateTime.Now.AddDays(2).AddHours(3), Price = 199.99m, AvailableSeats = 120, Airline = "United Airlines" },
            new Flight { Id = 3, FlightNumber = "DL303", Origin = "LAX", Destination = "MIA", DepartureTime = DateTime.Now.AddDays(3), ArrivalTime = DateTime.Now.AddDays(3).AddHours(5), Price = 349.99m, AvailableSeats = 180, Airline = "Delta Airlines" }
        };
    }

    // public async Task<List<Flight>> SearchFlightsAsync(string origin, string destination, DateTime departureDate)
    // {
    //     return await Task.FromResult(_flights
    //         .Where(f => f.Origin.Equals(origin, StringComparison.OrdinalIgnoreCase) &&
    //                    f.Destination.Equals(destination, StringComparison.OrdinalIgnoreCase) &&
    //                    f.DepartureTime.Date == departureDate.Date)
    //         .ToList());
    // }
    public async Task<List<Flight>> SearchFlightsAsync(string origin, string destination)
    {
        return await Task.FromResult(_flights
            .Where(f => f.Origin.Equals(origin, StringComparison.OrdinalIgnoreCase) &&
                       f.Destination.Equals(destination, StringComparison.OrdinalIgnoreCase))
            .ToList());
    }

    public async Task<List<Flight>> GetAllFlightsAsync()
    {
        return await Task.FromResult(_flights);
    }

    public async Task<Flight?> GetFlightByIdAsync(int id)
    {
        return await Task.FromResult(_flights.FirstOrDefault(f => f.Id == id));
    }
}