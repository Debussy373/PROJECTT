namespace PROJECTT.Models;

public class Airport
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public List<Flight> DepartureFlights { get; set; } = new();

    public List<Flight> ArrivalFlights { get; set; } = new();
}