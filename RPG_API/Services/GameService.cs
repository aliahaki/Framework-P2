
using Game.Api.Models;
using Game.Domain;
using Game.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using GameEntity = Game.Domain.Entities.Game;

namespace Game.Api.Services;

public class GameService
{
    // Week 4: verbinding met de database
    private readonly GameDbContext _context;

    // Week 5: service voor bewegen
    private readonly MovementService _movement;

    public GameService(
        GameDbContext context,
        MovementService movement)
    {
        _context = context;
        _movement = movement;
    }

    // Week 2: informatie over Quiz Challenge
    public SpelInformatie GetInfo()
    {
        return new SpelInformatie(
            "Quiz Challenge",
            "Beantwoord 10 vragen, verdien punten en gebruik je joker!",
            10
        );
    }

    // Week 2: quizvragen ophalen
    public List<QuizVraag> GetVragen()
    {
        return new List<QuizVraag>
        {
            new(
                1,
                "Wat is de hoofdstad van Frankrijk?",
                new[] { "Berlijn", "Parijs", "Madrid", "Rome" },
                2
            ),

            new(
                2,
                "Welke planeet wordt de rode planeet genoemd?",
                new[] { "Venus", "Jupiter", "Mars", "Saturnus" },
                3
            ),

            new(
                3,
                "Welke bestandsextensie gebruikt C#?",
                new[] { ".cs", ".html", ".css", ".php" },
                1
            ),

            new(
                4,
                "Hoeveel minuten zitten er in een uur?",
                new[] { "30", "60", "90", "100" },
                2
            ),

            new(
                5,
                "Welk dier zegt miauw?",
                new[] { "Hond", "Kat", "Koe", "Schaap" },
                2
            ),

            new(
                6,
                "Wat is 7 x 8?",
                new[] { "48", "54", "56", "64" },
                3
            ),

            new(
                7,
                "Welke HTTP-methode haalt gegevens op?",
                new[] { "GET", "DELETE", "PATCH", "POST" },
                1
            ),

            new(
                8,
                "Welke kleur krijg je als je blauw en geel mengt?",
                new[] { "Paars", "Oranje", "Rood", "Groen" },
                4
            ),

            new(
                9,
                "Welke oceaan ligt tussen Europa en Amerika?",
                new[]
                {
                    "Indische Oceaan",
                    "Atlantische Oceaan",
                    "Stille Oceaan",
                    "Zuidelijke Oceaan"
                },
                2
            ),

            new(
                10,
                "Hoeveel zijden heeft een zeshoek?",
                new[] { "4", "5", "6", "8" },
                3
            )
        };
    }

    // Week 4: nieuw spel opslaan in MySQL
    public async Task<GameResponse> StartAsync(StartGameRequest request)
    {
        // Spelernaam controleren
        if (request == null ||
            string.IsNullOrWhiteSpace(request.PlayerName))
        {
            throw new ArgumentException(
                "Je moet eerst een spelernaam invullen."
            );
        }

        // Nieuwe speler aanmaken
        Player speler = new Player
        {
            Name = request.PlayerName.Trim()
        };

        // Nieuwe game maken en koppelen aan de speler
        GameEntity game = new GameEntity
        {
            Player = speler,
            CurrentLocation = "Quizzaal",
            CurrentLevel = 1,
            IsFinished = false,
            IsWon = false,
            Score = 0,
            Lives = 3,
            CurrentQuestion = 1,
            JokerUsed = false
        };

        // Game toevoegen aan de database
        _context.Games.Add(game);

        // Speler en game opslaan in MySQL
        await _context.SaveChangesAsync();

        // Opgeslagen gegevens teruggeven aan de console
        return new GameResponse
        {
            Id = game.Id,
            PlayerName = speler.Name,
            CurrentLocation = game.CurrentLocation,
            Message = $"Welkom bij Quiz Challenge, {speler.Name}!",

            // Week 4: quizgegevens
            Score = game.Score,
            Lives = game.Lives,
            CurrentQuestion = game.CurrentQuestion,
            JokerUsed = game.JokerUsed,

            // Week 5: level en gezondheid
            CurrentLevel = game.CurrentLevel,
            CurrentRoomType = game.CurrentRoomType.ToString(),
            Health = speler.Health,
            MaxHealth = speler.MaxHealth,
            IsFinished = game.IsFinished,
            IsWon = game.IsWon
        };
    }

    // Week 4: opgeslagen game ophalen uit MySQL
    public async Task<GameResponse?> GetAsync(int gameId)
    {
        // Game zoeken met de bijbehorende speler
        var game = await _context.Games
            .Include(g => g.Player)
            .SingleOrDefaultAsync(g => g.Id == gameId);

        // Als de game niet bestaat
        if (game == null)
        {
            return null;
        }

        // Gegevens uit de database teruggeven als DTO
        return new GameResponse
        {
            Id = game.Id,
            PlayerName = game.Player.Name,
            CurrentLocation = game.CurrentLocation,
            Message = "Opgeslagen game gevonden!",

            // Week 4: quizgegevens
            Score = game.Score,
            Lives = game.Lives,
            CurrentQuestion = game.CurrentQuestion,
            JokerUsed = game.JokerUsed,

            // Week 5: level en gezondheid
            CurrentLevel = game.CurrentLevel,
            CurrentRoomType = game.CurrentRoomType.ToString(),
            Health = game.Player.Health,
            MaxHealth = game.Player.MaxHealth,
            IsFinished = game.IsFinished,
            IsWon = game.IsWon
        };
    }

    // Week 4: spelvoortgang bijwerken in MySQL
    public async Task<GameResponse?> UpdateAsync(
        int gameId,
        UpdateGameRequest request)
    {
        // Nieuwe gegevens controleren
        if (request == null ||
            request.Score < 0 ||
            request.Score > 100 ||
            request.Score % 10 != 0 ||
            request.Lives < 0 ||
            request.Lives > 3 ||
            request.CurrentQuestion < 1 ||
            request.CurrentQuestion > 11)
        {
            throw new ArgumentException("Ongeldige spelgegevens.");
        }

        // Game zoeken met de bijbehorende speler
        var game = await _context.Games
            .Include(g => g.Player)
            .SingleOrDefaultAsync(g => g.Id == gameId);

        // Game bestaat niet
        if (game == null)
        {
            return null;
        }

        // Controleren of het spel al klaar is
        if (game.IsFinished)
        {
            throw new ArgumentException("Dit spel is al afgelopen.");
        }

        // Voortgang aanpassen
        game.Score = request.Score;
        game.Lives = request.Lives;
        game.CurrentQuestion = request.CurrentQuestion;
        game.JokerUsed = request.JokerUsed;

        // Controleren of de quiz afgelopen is
        game.IsFinished = game.Lives == 0 ||
                          game.CurrentQuestion > 10;

        game.IsWon = game.IsFinished && game.Lives > 0;

        // Gegevens opslaan in MySQL
        await _context.SaveChangesAsync();

        // Bijgewerkte gegevens teruggeven
        return new GameResponse
        {
            Id = game.Id,
            PlayerName = game.Player.Name,
            CurrentLocation = game.CurrentLocation,
            Message = "Spelvoortgang opgeslagen!",

            // Week 4: quizgegevens
            Score = game.Score,
            Lives = game.Lives,
            CurrentQuestion = game.CurrentQuestion,
            JokerUsed = game.JokerUsed,

            // Week 5: level en gezondheid
            CurrentLevel = game.CurrentLevel,
            CurrentRoomType = game.CurrentRoomType.ToString(),
            Health = game.Player.Health,
            MaxHealth = game.Player.MaxHealth,
            IsFinished = game.IsFinished,
            IsWon = game.IsWon
        };
    }

    // Week 5: bewegen naar het volgende level
    public async Task<GameResponse> MoveAsync(int gameId)
    {
        // MovementService bepaalt de spelregels
        return await _movement.MoveAsync(gameId);
    }
}

// DTO voor spelinformatie
public record SpelInformatie(
    string Titel,
    string Omschrijving,
    int AantalVragen
);

// DTO voor quizvragen
public record QuizVraag(
    int Id,
    string Vraag,
    string[] Antwoorden,
    int JuistAntwoord
);
