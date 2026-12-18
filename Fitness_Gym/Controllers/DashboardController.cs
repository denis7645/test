using Fitness_Gym.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fitness_Gym.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var today = DateTime.Today;

        // 1. Выручка за сегодня
        var todayRevenue = await _context.Memberships
            .Where(m => m.SaleDate.Date == today)
            .SumAsync(m => m.Amount);

        // 2. Общая выручка за всё время
        var totalRevenue = await _context.Memberships.SumAsync(m => m.Amount);

        // 3. Количество клиентов
        var totalClients = await _context.Clients.CountAsync();

        // 4. Количество занятых слотов на сегодня
        var todayBookings = await _context.Bookings
            .CountAsync(b => b.Slot.SlotDate.Date == today && b.Status != "Cancelled");

        // 5. Общее количество слотов на сегодня
        var todaySlots = await _context.ScheduleSlots
            .CountAsync(s => s.SlotDate.Date == today);

        return Ok(new
        {
            todayRevenue,
            totalRevenue,
            totalClients,
            todayBookings,
            todaySlots
        });
    }
}
