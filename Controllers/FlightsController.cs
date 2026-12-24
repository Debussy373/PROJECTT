
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PROJECTT.Data;

namespace PROJECTT.Controllers;

public class FlightsController : Controller
{
    private readonly ApplicationDbContext _context;

    public FlightsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(
        string? departure,
        string? arrival,
        string? sortOrder)
    {
        var flights = _context.Flights
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .Include(f => f.Aircraft)
            .AsQueryable();

        if (!string.IsNullOrEmpty(departure))
        {
            flights = flights.Where(f =>
                f.DepartureAirport.City.Contains(departure));
        }

        if (!string.IsNullOrEmpty(arrival))
        {
            flights = flights.Where(f =>
                f.ArrivalAirport.City.Contains(arrival));
        }

        var result = await flights.ToListAsync();

        result = sortOrder switch
        {
            "price" => result.OrderBy(f => f.Price).ToList(),
            "price_desc" => result.OrderByDescending(f => f.Price).ToList(),
            "date" => result.OrderBy(f => f.DepartureTime).ToList(),
            _ => result.OrderBy(f => f.Id).ToList()
        };

        ViewBag.Departure = departure;
        ViewBag.Arrival = arrival;
        ViewBag.SortOrder = sortOrder;

        return View(result);
    }
}
