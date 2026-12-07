
using Microsoft.AspNetCore.Mvc;
using Game.Api.Services;
using Game.Api.Models;

namespace Game.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameController : ControllerBase
{
    private readonly GameService _gameService;

    // Service ontvangen via dependency injection
    public GameController(GameService gameService)
    {
        _gameService = gameService;
    }

    // Week 1: status controleren
    [HttpGet("status")]
    public IActionResult Status()
    {
        return Ok(new
        {
            message = "API werkt"
        });
    }

    // Week 2: spelinformatie ophalen
    [HttpGet("info")]
    public IActionResult Info()
    {
        return Ok(_gameService.GetInfo());
    }

    // Week 2: quizvragen ophalen
    [HttpGet("vragen")]
    public IActionResult Vragen()
    {
        return Ok(_gameService.GetVragen());
    }

    // Week 3 en 4: nieuw spel starten en opslaan in MySQL
    [HttpPost]
    public async Task<ActionResult<GameResponse>> Start(
        StartGameRequest request)
    {
        try
        {
            // GameService maakt de speler en game aan
            GameResponse spel = await _gameService.StartAsync(request);

            // HTTP 200: spel succesvol aangemaakt
            return Ok(spel);
        }
        catch (ArgumentException uitzondering)
        {
            // HTTP 400: ongeldige spelernaam
            return BadRequest(new
            {
                message = uitzondering.Message
            });
        }
    }

    // Week 4: opgeslagen game ophalen via het ID
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GameResponse>> GetGame(int id)
    {
        // Game ophalen via GameService
        GameResponse? game = await _gameService.GetAsync(id);

        // HTTP 404: game bestaat niet
        if (game == null)
        {
            return NotFound(new
            {
                message = "Deze game bestaat niet."
            });
        }

        // HTTP 200: opgeslagen game teruggeven
        return Ok(game);
    }

    // Week 4: spelvoortgang bijwerken via PUT
    [HttpPut("{id:int}")]
    public async Task<ActionResult<GameResponse>> UpdateGame(
        int id,
        UpdateGameRequest request)
    {
        try
        {
            // GameService werkt de voortgang bij in MySQL
            GameResponse? game = await _gameService.UpdateAsync(id, request);

            // HTTP 404: game bestaat niet
            if (game == null)
            {
                return NotFound(new
                {
                    message = "Deze game bestaat niet."
                });
            }

            // HTTP 200: voortgang succesvol opgeslagen
            return Ok(game);
        }
        catch (ArgumentException uitzondering)
        {
            // HTTP 400: ongeldige spelgegevens
            return BadRequest(new
            {
                message = uitzondering.Message
            });
        }
    }

    // Week 5: bewegen naar het volgende level
    [HttpPost("{id:int}/move")]
    public async Task<ActionResult<GameResponse>> Move(int id)
    {
        try
        {
            // GameService geeft de actie door aan MovementService
            GameResponse game = await _gameService.MoveAsync(id);

            // HTTP 200: beweging gelukt
            return Ok(game);
        }
        catch (KeyNotFoundException uitzondering)
        {
            // HTTP 404: game bestaat niet
            return NotFound(new
            {
                message = uitzondering.Message
            });
        }
        catch (InvalidOperationException uitzondering)
        {
            // HTTP 409: game is al afgelopen
            return Conflict(new
            {
                message = uitzondering.Message
            });
        }
    }
}
