using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PROJECTT.Data;
using PROJECTT.Models;

namespace PROJECTT.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ApplicationDbContext _context;

    public CartController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var items = await _context.CartItems
            .Where(c => c.UserId == userId)
            .Include(c => c.Flight)
                .ThenInclude(f => f.DepartureAirport)
            .Include(c => c.Flight)
                .ThenInclude(f => f.ArrivalAirport)
            .ToListAsync();

        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int flightId)
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var flight = await _context.Flights.FindAsync(flightId);

        if (flight == null)
            return NotFound();

        var item = await _context.CartItems
            .FirstOrDefaultAsync(c =>
                c.UserId == userId && c.FlightId == flightId);

        if (item == null)
        {
            _context.CartItems.Add(new CartItem
            {
                UserId = userId,
                FlightId = flightId,
                Quantity = 1
            });
        }
        else
        {
            if (item.Quantity >= flight.AvailableSeats)
            {
                TempData["Error"] = "Недостаточно свободных мест.";
                return RedirectToAction("Index", "Flights");
            }

            item.Quantity++;
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = "Рейс добавлен в корзину.";

        return RedirectToAction("Index", "Flights");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int id)
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var item = await _context.CartItems
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (item == null)
            return NotFound();

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Рейс удалён из корзины.";

        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Checkout()
{
    var userId = int.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    var items = await _context.CartItems
        .Where(c => c.UserId == userId)
        .Include(c => c.Flight)
        .ToListAsync();

    if (!items.Any())
    {
        TempData["Error"] = "Корзина пуста.";
        return RedirectToAction(nameof(Index));
    }

    var user = await _context.Users.FindAsync(userId);

    if (user == null)
        return NotFound();

    foreach (var item in items)
    {
        if (item.Quantity <= 0 ||
            item.Quantity > item.Flight.AvailableSeats)
        {
            TempData["Error"] =
                "Недостаточно свободных мест для оформления заказа.";

            return RedirectToAction(nameof(Index));
        }
    }

    await using var transaction =
        await _context.Database.BeginTransactionAsync();

    try
    {
        var booking = new Booking
        {
            UserId = userId,
            BookingDate = DateTime.Now,
            TotalPrice = items.Sum(
                item => item.Flight.Price * item.Quantity),
            Status = "Новый"
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        foreach (var item in items)
        {
            for (int i = 0; i < item.Quantity; i++)
            {
                _context.BookingTickets.Add(new BookingTicket
                {
                    BookingId = booking.Id,
                    FlightId = item.FlightId,
                    Price = item.Flight.Price,
                    PassengerName = user.FullName
                });
            }

            item.Flight.AvailableSeats -= item.Quantity;
        }

        _context.CartItems.RemoveRange(items);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Success"] =
            "Заказ успешно оформлен! Номер заказа: " + booking.Id;
    }
    catch
    {
        await transaction.RollbackAsync();

        TempData["Error"] =
            "Не удалось оформить заказ. Попробуйте ещё раз.";
    }

    return RedirectToAction(nameof(Index));
}

}