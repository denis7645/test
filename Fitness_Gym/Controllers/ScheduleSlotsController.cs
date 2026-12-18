using Fitness_Gym.Data;
using Fitness_Gym.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fitness_Gym.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ScheduleSlotsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ScheduleSlotsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{date}")]
    public async Task<IActionResult> GetSlotsByDate(DateTime date)
    {
        var slots = await _context.ScheduleSlots
            .Include(s => s.Trainer)
            .Where(s => s.SlotDate.Date == date.Date)
            .Select(s => new
            {
                s.Code,
                TrainerName = s.Trainer!.FullName,
                s.StartTime,
                s.EndTime,
                s.Capacity,
                // Получаем список имен записанных клиентов
                BookedClients = _context.Bookings
                    .Where(b => b.SlotCode == s.Code && b.Status != "Cancelled")
                    .Select(b => new { b.Code, Name = b.Client!.FullName })
                    .ToList()
            })
            .ToListAsync();

        return Ok(slots);
    }

    [HttpPost]

    public async Task<ActionResult<ScheduleSlot>> PostSlot (ScheduleSlot slot)
    {
        _context.ScheduleSlots.Add(slot);
        await _context.SaveChangesAsync();
        return Ok(slot);
    }
}
