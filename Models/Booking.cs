namespace PROJECTT.Models;

public class Booking
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public DateTime BookingDate { get; set; }

    public decimal TotalPrice { get; set; }

    public string Status { get; set; } = "Новый";

    public List<BookingTicket> Tickets { get; set; } = new();
}