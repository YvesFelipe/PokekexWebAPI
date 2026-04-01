using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pokedex.WebAPI.Data;
using Pokedex.WebAPI.Models;

[ApiController]
[Route("moves")]
public class MovesController : ControllerBase
{
    private readonly AppDbContext _context;

    public MovesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<Moves>> AddMove(Moves move)
    {
        _context.PkMoves.Add(move);
        await _context.SaveChangesAsync();

        return Ok(move);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMove(int id)
    {
        var move = await _context.PkMoves.FindAsync(id);

        if (move == null)
            return NotFound();

        _context.PkMoves.Remove(move);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}