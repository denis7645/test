using Fitness_Gym.Data;
using Fitness_Gym.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fitness_Gym.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MembershipTypesController: ControllerBase
{
    private readonly AppDbContext _context;

    public MembershipTypesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MembershipType>>> GetMembershipTypes()
    {
        return await _context.MembershipTypes.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<MembershipType>> PostMembershipType(MembershipType type)
    {
        _context.MembershipTypes.Add(type);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetMembershipTypes), new { id = type.Code }, type);
    }
}
