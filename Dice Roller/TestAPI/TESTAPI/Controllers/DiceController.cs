using Microsoft.AspNetCore.Mvc;
using TESTAPI.Models;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class DiceRollController : ControllerBase
{
    private readonly AppDbContext _context;

    public DiceRollController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> SaveRoll([FromBody] DiceRoll roll)
    {
        // Log to console
        Console.WriteLine($"Received roll: {roll.Roll1} + {roll.Roll2} = {roll.Sum} at {roll.Timestamp}");

        // Save to SQL Server
        _context.DiceRolls.Add(roll);
        var result = await _context.SaveChangesAsync();
        Console.WriteLine($"Rows affected: {result}");

        return Ok("Dice roll saved to database.");
    }
}