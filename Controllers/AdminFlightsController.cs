using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PROJECTT.Data;
using PROJECTT.Models;
using PROJECTT.ViewModels;

namespace PROJECTT.Controllers;

[Authorize(Roles = "Admin")]
public class AdminFlightsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminFlightsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var flights = await _context.Flights
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .Include(f => f.Aircraft)
            .ToListAsync();

        return View(flights);
    }

    // Страница создания рейса
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadLists();
        return View();
    }

    // Сохранение нового рейса
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateFlightViewModel model)
    {
        if (model.DepartureAirportId == model.ArrivalAirportId)
        {
            ModelState.AddModelError("", "Аэропорты отправления и прибытия должны отличаться.");
        }

        if (model.ArrivalTime <= model.DepartureTime)
        {
            ModelState.AddModelError("", "Время прилёта должно быть позже времени вылета.");
        }

        var aircraft = await _context.Aircraft
            .FirstOrDefaultAsync(a => a.Id == model.AircraftId);

        if (aircraft == null)
        {
            ModelState.AddModelError("AircraftId", "Выбранный самолёт не найден.");
        }
        else if (model.AvailableSeats > aircraft.SeatCapacity)
        {
            ModelState.AddModelError(
                "AvailableSeats",
                "Количество свободных мест не может превышать вместимость самолёта.");
        }

        var airportsExist = await _context.Airports
            .AnyAsync(a => a.Id == model.DepartureAirportId)
            && await _context.Airports
                .AnyAsync(a => a.Id == model.ArrivalAirportId);

        if (!airportsExist)
        {
            ModelState.AddModelError("", "Выбранный аэропорт не найден.");
        }

        if (!ModelState.IsValid)
        {
            await LoadLists();
            return View(model);
        }

        var flight = new Flight
        {
            FlightNumber = model.FlightNumber.Trim(),
            DepartureAirportId = model.DepartureAirportId,
            ArrivalAirportId = model.ArrivalAirportId,
            AircraftId = model.AircraftId,
            DepartureTime = model.DepartureTime,
            ArrivalTime = model.ArrivalTime,
            Price = model.Price,
            AvailableSeats = model.AvailableSeats
        };

        _context.Flights.Add(flight);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Рейс успешно добавлен.";

        return RedirectToAction(nameof(Index));
    }

    // Загрузка аэропортов и самолётов для списков
    private async Task LoadLists()
    {
        ViewBag.DepartureAirports = new SelectList(
            await _context.Airports.ToListAsync(),
            "Id", "City");

        ViewBag.ArrivalAirports = new SelectList(
            await _context.Airports.ToListAsync(),
            "Id", "City");

        ViewBag.Aircraft = new SelectList(
            await _context.Aircraft.ToListAsync(),
            "Id", "Model");
    }

    [HttpGet]
public async Task<IActionResult> Edit(int id)
{
    var flight = await _context.Flights.FindAsync(id);

    if (flight == null)
        return NotFound();

    await LoadLists();

    var model = new CreateFlightViewModel
    {
        FlightNumber = flight.FlightNumber,
        DepartureAirportId = flight.DepartureAirportId,
        ArrivalAirportId = flight.ArrivalAirportId,
        AircraftId = flight.AircraftId,
        DepartureTime = flight.DepartureTime,
        ArrivalTime = flight.ArrivalTime,
        Price = flight.Price,
        AvailableSeats = flight.AvailableSeats
    };

    return View(model);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, CreateFlightViewModel model)
{
    var flight = await _context.Flights.FindAsync(id);

    if (flight == null)
        return NotFound();

    if (model.DepartureAirportId == model.ArrivalAirportId)
        ModelState.AddModelError("", "Аэропорты должны отличаться.");

    if (model.ArrivalTime <= model.DepartureTime)
        ModelState.AddModelError("", "Время прилёта должно быть позже вылета.");

    var aircraft = await _context.Aircraft
        .FirstOrDefaultAsync(a => a.Id == model.AircraftId);

    if (aircraft == null)
        ModelState.AddModelError("AircraftId", "Самолёт не найден.");
    else if (model.AvailableSeats > aircraft.SeatCapacity)
        ModelState.AddModelError("AvailableSeats", "Слишком много свободных мест.");

    if (!await _context.Airports.AnyAsync(a => a.Id == model.DepartureAirportId) ||
        !await _context.Airports.AnyAsync(a => a.Id == model.ArrivalAirportId))
        ModelState.AddModelError("", "Аэропорт не найден.");

    if (!ModelState.IsValid)
    {
        await LoadLists();
        return View(model);
    }

    flight.FlightNumber = model.FlightNumber.Trim();
    flight.DepartureAirportId = model.DepartureAirportId;
    flight.ArrivalAirportId = model.ArrivalAirportId;
    flight.AircraftId = model.AircraftId;
    flight.DepartureTime = model.DepartureTime;
    flight.ArrivalTime = model.ArrivalTime;
    flight.Price = model.Price;
    flight.AvailableSeats = model.AvailableSeats;

    await _context.SaveChangesAsync();

    TempData["Success"] = "Рейс успешно изменён.";

    return RedirectToAction(nameof(Index));
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Delete(int id)
{
    var flight = await _context.Flights.FindAsync(id);

    if (flight == null)
        return NotFound();

    if (await _context.BookingTickets.AnyAsync(t => t.FlightId == id) ||
        await _context.CartItems.AnyAsync(c => c.FlightId == id))
    {
        TempData["Error"] = "Нельзя удалить рейс, который находится в заказе или корзине.";
        return RedirectToAction(nameof(Index));
    }

    _context.Flights.Remove(flight);
    await _context.SaveChangesAsync();

    TempData["Success"] = "Рейс удалён.";

    return RedirectToAction(nameof(Index));
}
}