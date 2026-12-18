using Fitness_Gym.Data;
using Fitness_Gym.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Fitness_Gym.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TrainersController : ControllerBase
{
    private readonly AppDbContext _context;

    public TrainersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Trainer>>> GetTrainers()
    {
        return await _context.Trainers.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Trainer>> PostTrainer(Trainer trainer)
    {
        _context.Trainers.Add(trainer);
        await _context.SaveChangesAsync();
        return Ok(trainer);
    }
}
