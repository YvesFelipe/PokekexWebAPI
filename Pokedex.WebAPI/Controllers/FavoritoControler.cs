using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pokedex.WebAPI.Data;
using Pokedex.WebAPI.Models;

[ApiController]
[Route("favoritos")]
public class FavoritosController : ControllerBase
{
    private readonly AppDbContext _context;

    public FavoritosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<IEnumerable<Favorito>>> GetFavoritos(int userId)
    {
        return await _context.PkFavoritos
            .Where(f => f.IdUsuario == userId)
            .ToListAsync();
    }

    [HttpPost]
    public async Task<IActionResult> AddFavorito(Favorito favorito)
    {
        _context.PkFavoritos.Add(favorito);
        await _context.SaveChangesAsync();

        return Ok();
    }

    [HttpDelete]
    public async Task<IActionResult> RemoveFavorito(int userId, int pokeId)
    {
        var fav = await _context.PkFavoritos.FindAsync(userId, pokeId);

        if (fav == null)
            return NotFound();

        _context.PkFavoritos.Remove(fav);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}