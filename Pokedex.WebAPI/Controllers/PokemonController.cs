using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pokedex.WebAPI.Data;
using Pokedex.WebAPI.Models;

[ApiController]
[Route("pokemon")]
public class PokemonController : ControllerBase
{
    private readonly AppDbContext _context;

    public PokemonController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pokemon>>> GetAll()
    {
        return await _context.PkPokemon.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Pokemon>> Get(int id)
    {
        var pokemon = await _context.PkPokemon.FindAsync(id);

        if (pokemon == null)
            return NotFound();

        return pokemon;
    }

    [HttpPost]
    public async Task<ActionResult<Pokemon>> Create(Pokemon pokemon)
    {
        _context.PkPokemon.Add(pokemon);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = pokemon.Id }, pokemon);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var pokemon = await _context.PkPokemon.FindAsync(id);

        if (pokemon == null)
            return NotFound();

        _context.PkPokemon.Remove(pokemon);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}