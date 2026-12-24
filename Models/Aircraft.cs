namespace PROJECTT.Models;

public class Aircraft
{
    public int Id { get; set; }

    public string Model { get; set; } = string.Empty;

    public string RegistrationNumber { get; set; } = string.Empty;

    public int SeatCapacity { get; set; }

    public List<Flight> Flights { get; set; } = new();
}