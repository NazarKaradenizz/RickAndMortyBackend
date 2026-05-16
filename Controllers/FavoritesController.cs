using Microsoft.AspNetCore.Mvc;
using RickAndMortyBackend.Models;
using RickAndMortyBackend.Services;

namespace RickAndMortyBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FavoritesController : ControllerBase
{
    private readonly FavoritesService _favoritesService;

    public FavoritesController(FavoritesService favoritesService)
    {
        _favoritesService = favoritesService;
    }

    [HttpGet]
    public async Task<ActionResult<List<FavoriteCharacter>>> Get([FromQuery] string userId)
    {
        var favorites = await _favoritesService.GetAsync(userId);
        return Ok(favorites);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] FavoriteCharacter newFavorite)
    {
        await _favoritesService.CreateAsync(newFavorite);
        return CreatedAtAction(nameof(Get), new { userId = newFavorite.UserId }, newFavorite);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] string userId, [FromQuery] int characterId)
    {
        await _favoritesService.RemoveAsync(userId, characterId);
        return NoContent();
    }
}