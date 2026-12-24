namespace PROJECTT.Models;

public class BookingTicket
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public Booking Booking { get; set; } = null!;

    public int FlightId { get; set; }

    public Flight Flight { get; set; } = null!;

    public decimal Price { get; set; }

    public string PassengerName { get; set; } = string.Empty;
}