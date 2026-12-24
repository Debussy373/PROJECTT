using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PROJECTT.Data;

namespace PROJECTT.Controllers;

[Authorize(Roles = "Admin,Manager")]
public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;

    public OrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Tickets)
                .ThenInclude(t => t.Flight)
                    .ThenInclude(f => f.DepartureAirport)
            .Include(b => b.Tickets)
                .ThenInclude(t => t.Flight)
                    .ThenInclude(f => f.ArrivalAirport)
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync();

        return View(orders);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, string status)
    {
        var allowedStatuses = new[]
        {
            "Новый",
            "В обработке",
            "Подтверждён",
            "Отменён"
        };

        if (!allowedStatuses.Contains(status))
            return BadRequest("Недопустимый статус.");

        var order = await _context.Bookings.FindAsync(id);

        if (order == null)
            return NotFound();

        order.Status = status;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Статус заказа изменён.";

        return RedirectToAction(nameof(Index));
    }
}