using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fitness_Gym.Models;
using Fitness_Gym.Data;

[Route("api/[controller]")]
[ApiController]
public class ClientsController : ControllerBase
{
    private readonly AppDbContext _context;
    public ClientsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Client
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Client>>> GetClient()
    {
        return await _context.Clients.Include(c => c.Trainer).ToListAsync();
    }

    // GET: api/Client/5
    [HttpGet("{code}")]
    public async Task<ActionResult<Client>> GetClient(int code)
    {
        var client = await _context.Clients.FindAsync(code);

        if (client == null)
        {
            return NotFound();
        }

        return client;
    }

    // PUT: api/Client/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{code}")]
    public async Task<IActionResult> PutClient(int? code, Client client)
    {
        if (code != client.Code)
        {
            return BadRequest();
        }

        _context.Entry(client).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ClientExists(code))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Client
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Client>> PostClient(Client client)
    {
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetClient", new { code = client.Code }, client);
    }

    // DELETE: api/Client/5
    [HttpDelete("{code}")]
    public async Task<IActionResult> DeleteClient(int? code)
    {
        var client = await _context.Clients.FindAsync(code);
        if (client == null)
        {
            return NotFound();
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ClientExists(int? code)
    {
        return _context.Clients.Any(e => e.Code == code);
    }
}
