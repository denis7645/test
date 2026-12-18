using Fitness_Gym.Data;
using Fitness_Gym.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fitness_Gym.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public BookingsController(AppDbContext context)
    {
        _context = context;
    }
    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] BookingRequest request)
    {
        var activeMembership = await _context.Memberships
            .Where(m => m.ClientCode == request.ClientCode && m.EndDate >= DateTime.Now)
            .FirstOrDefaultAsync();

        if (activeMembership == null)
        {
            return BadRequest("У клиента нет действующего абонемента.");
        }

        var isSlotBooked = await _context.Bookings
            .AnyAsync(b => b.SlotCode == request.SlotCode && b.Status != "Cancelled");

        var client = await _context.Clients.FindAsync(request.ClientCode);
        var slot = await _context.ScheduleSlots.FindAsync(request.SlotCode);

        if (client != null && slot != null && client.TrainerCode == null)
        {
            client.TrainerCode = slot.TrainerCode;
            _context.Entry(client).State = EntityState.Modified;
        }

        //var slot = await _context.ScheduleSlots.FindAsync(request.SlotCode);
        if (slot == null) return BadRequest("Слот не найден.");

        var currentBookingsCount = await _context.Bookings
            .CountAsync(b => b.SlotCode == request.SlotCode && b.Status != "Cancelled");

        if (currentBookingsCount >= slot.Capacity)
        {
            return BadRequest("На это занятие больше нет свободных мест.");
        }
        var booking = new Booking
        {
            SlotCode = request.SlotCode,
            ClientCode = request.ClientCode,
            Status = "Booked"
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();
        return Ok("Клиент записан!");
    }
    [HttpPut("cancel/{id}")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound("Бронь не найдена.");
        }

        booking.Status = "Cancelled"; // Меняем статус вместо удаления
        await _context.SaveChangesAsync();

        return Ok("Запись отменена.");
    }
    public class BookingRequest
    {
        public int ClientCode { get; set; }
        public int SlotCode { get; set; }
    }
}
