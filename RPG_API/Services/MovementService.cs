
using Game.Api.Features.Game;
using Game.Api.Models;
using Game.Domain;
using Microsoft.EntityFrameworkCore;

namespace Game.Api.Services;

public class MovementService
{
    private readonly GameDbContext _context;

    public MovementService(GameDbContext context)
    {
        _context = context;
    }

    // Week 5: speler naar het volgende level bewegen
    public async Task<GameResponse> MoveAsync(int gameId)
    {
        // 1. Game ophalen uit MySQL
        var game = await _context.Games
            .Include(g => g.Player)
            .SingleOrDefaultAsync(g => g.Id == gameId);

        if (game == null)
        {
            throw new KeyNotFoundException(
                "Deze game bestaat niet."
            );
        }

        // 2. Controleren of bewegen is toegestaan
        if (game.IsFinished || game.CurrentLevel >= 10)
        {
            throw new InvalidOperationException(
                "Deze game is al afgelopen."
            );
        }

        // 3. Volgende level bepalen
        int volgendLevel = game.CurrentLevel + 1;

        RoomType nieuweRuimte;

        if (volgendLevel == 10)
        {
            nieuweRuimte = RoomType.Exit;
        }
        else if (IsRestLevel(volgendLevel))
        {
            nieuweRuimte = RoomType.Rest;
        }
        else
        {
            nieuweRuimte = RoomType.Normal;
        }

        // 4. Speltoestand aanpassen
        game.CurrentLevel = volgendLevel;
        game.CurrentRoomType = nieuweRuimte;

        string bericht;

        if (nieuweRuimte == RoomType.Rest)
        {
            // Gezondheid herstellen bij een rustplaats
            game.Player.Health = game.Player.MaxHealth;

            game.CurrentLocation = "Rustplaats";

            bericht = "Je bent bij een rustplaats! " +
                     "Je gezondheid is volledig hersteld.";
        }
        else if (nieuweRuimte == RoomType.Exit)
        {
            // Level 10 is de uitgang
            game.CurrentLocation = "Uitgang";
            game.IsFinished = true;
            game.IsWon = true;

            bericht = "Gefeliciteerd! Je hebt de uitgang bereikt!";
        }
        else
        {
            // Normale ruimte
            game.CurrentLocation = "Normale ruimte";

            bericht = "Je bent naar het volgende level gegaan.";
        }

        // Nieuwe toestand opslaan in MySQL
        await _context.SaveChangesAsync();

        // 5. Resultaat teruggeven aan de console
        return new GameResponse
        {
            Id = game.Id,
            PlayerName = game.Player.Name,
            CurrentLocation = game.CurrentLocation,
            CurrentLevel = game.CurrentLevel,
            CurrentRoomType = game.CurrentRoomType.ToString(),
            Health = game.Player.Health,
            MaxHealth = game.Player.MaxHealth,
            IsFinished = game.IsFinished,
            IsWon = game.IsWon,
            Message = bericht,
            Score = game.Score,
            Lives = game.Lives,
            CurrentQuestion = game.CurrentQuestion,
            JokerUsed = game.JokerUsed
        };
    }

    // Rustplaatsen op level 3, 6 en 9
    private static bool IsRestLevel(int level)
    {
        return level == 3 || level == 6 || level == 9;
    }
}
