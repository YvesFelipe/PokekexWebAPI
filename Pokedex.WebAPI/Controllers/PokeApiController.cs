using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("pokeapi")]
public class PokeApiController : ControllerBase
{
    private readonly HttpClient _httpClient;

    public PokeApiController(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    [HttpGet("pokemon/{id}")]
    public async Task<IActionResult> GetPokemon(int id)
    {
        var response = await _httpClient.GetAsync($"https://pokeapi.co/api/v2/pokemon/{id}");

        if (!response.IsSuccessStatusCode)
            return NotFound();

        var data = await response.Content.ReadAsStringAsync();

        return Content(data, "application/json");
    }

    [HttpGet("move/{id}")]
    public async Task<IActionResult> GetMove(int id)
    {
        var response = await _httpClient.GetAsync($"https://pokeapi.co/api/v2/move/{id}");

        if (!response.IsSuccessStatusCode)
            return NotFound();

        var data = await response.Content.ReadAsStringAsync();

        return Content(data, "application/json");
    }
}