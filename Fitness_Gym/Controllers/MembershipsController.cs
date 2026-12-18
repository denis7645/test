using Fitness_Gym.Data;
using Fitness_Gym.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fitness_Gym.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MembershipsController : ControllerBase
{
    private readonly AppDbContext _context;

    public MembershipsController(AppDbContext context)
    {
        _context = context;
    }

    // Получить все продажи
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Membership>>> GetMemberships()
    {
        return await _context.Memberships
            .Include(m => m.Client)
            .Include(m => m.Type)
            .ToListAsync();
    }

    // Продать абонемент
    [HttpPost]
    public async Task<ActionResult<Membership>> PostMembership(Membership membership)
    {
        var membershipType = await _context.MembershipTypes.FindAsync(membership.TypeCode);
        if (membershipType == null)
        {
            return BadRequest("Указанный тип абонемента не существует.");
        }

        membership.StartDate = DateTime.Now;
        membership.SaleDate = DateTime.Now;
        membership.EndDate = membership.StartDate.AddDays(membershipType.DurationsDay);
        membership.Amount = membershipType.Price;

        _context.Memberships.Add(membership);
        await _context.SaveChangesAsync();

        return Ok(membership);
    }

    // Заморозка абонемента (ТОЛЬКО ОДИН РАЗ!)
    [HttpPost("{id}/freeze")]
    public async Task<IActionResult> FreezeMembership(int id, [FromBody] FreezeRequest request)
    {
        var membership = await _context.Memberships.FindAsync(id);
        if (membership == null)
        {
            return NotFound("Абонемент не найден.");
        }

        if (membership.EndDate < DateTime.Now)
        {
            return BadRequest("Нельзя заморозить уже истекший абонемент.");
        }

        if (membership.IsFrozen)
        {
            return BadRequest("Абонемент уже находится в заморозке.");
        }

        if (request.Days <= 0 || request.Days > 90)
        {
            return BadRequest("Количество дней для заморозки должно быть от 1 до 90.");
        }

        membership.IsFrozen = true;
        membership.FrozenDays = request.Days;
        membership.FreezeStartDate = DateTime.Now;
        membership.EndDate = membership.EndDate.AddDays(request.Days);

        await _context.SaveChangesAsync();

        return Ok(new { message = "Абонемент успешно заморожен", newEndDate = membership.EndDate });
    }

    // Разморозка абонемента
    [HttpPost("{id}/unfreeze")]
    public async Task<IActionResult> UnfreezeMembership(int id)
    {
        var membership = await _context.Memberships.FindAsync(id);
        if (membership == null) return NotFound("Абонемент не найден.");

        if (!membership.IsFrozen || membership.FreezeStartDate == null)
            return BadRequest("Абонемент не заморожен.");

        var daysPassed = (DateTime.Now.Date - membership.FreezeStartDate.Value.Date).Days;
        var daysToRefund = membership.FrozenDays - daysPassed;

        if (daysToRefund > 0)
        {
            membership.EndDate = membership.EndDate.AddDays(-daysToRefund);
        }

        membership.IsFrozen = false;
        membership.FrozenDays = 0;
        membership.FreezeStartDate = null;

        await _context.SaveChangesAsync();

        return Ok(new { message = "Абонемент разморожен", newEndDate = membership.EndDate, refundedDays = daysToRefund > 0 ? daysToRefund : 0 });
    }
}

// DTO для запроса заморозки (можно оставить внизу файла)
public class FreezeRequest
{
    public int Days { get; set; }
}