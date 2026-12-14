
using System.Net.Http.Json;
using System.Text.Json;

namespace RPG_Console;

public static class SpelActies
{
    // Week 3 en 4: nieuw spel starten via POST
    public static async Task StartNieuwSpel(HttpClient httpClient)
    {
        Console.Write("Wat is jouw naam? ");
        string naam = Console.ReadLine()?.Trim() ?? "";

        GameResponseDto? nieuwSpel;

        try
        {
            // Nieuwe speler en game aanmaken via de API
            using HttpResponseMessage antwoord =
                await httpClient.PostAsJsonAsync(
                    "api/game",
                    new StartGameRequestDto(naam)
                );

            // Controleren of het starten is gelukt
            if (!antwoord.IsSuccessStatusCode)
            {
                if ((int)antwoord.StatusCode == 400)
                {
                    Console.WriteLine(
                        "Je moet eerst een spelernaam invullen."
                    );
                }
                else
                {
                    Console.WriteLine(
                        $"Spel starten mislukt. HTTP {(int)antwoord.StatusCode}."
                    );
                }

                return;
            }

            // JSON omzetten naar een DTO
            nieuwSpel =
                await antwoord.Content.ReadFromJsonAsync<GameResponseDto>();
        }
        catch (HttpRequestException)
        {
            Console.WriteLine("Kan geen verbinding maken met de API.");
            return;
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("De API reageert niet op tijd.");
            return;
        }
        catch (JsonException)
        {
            Console.WriteLine("Ongeldig antwoord van de API.");
            return;
        }

        if (nieuwSpel == null)
        {
            Console.WriteLine("Geen spelgegevens ontvangen.");
            return;
        }

        // Nieuw spel tonen
        Console.WriteLine();
        Console.WriteLine(nieuwSpel.Message);
        Console.WriteLine($"Spel-ID: {nieuwSpel.Id}");
        Console.WriteLine($"Locatie: {nieuwSpel.CurrentLocation}");

        // Quiz starten vanuit QuizActies.cs
        await QuizActies.SpeelQuiz(httpClient, nieuwSpel);
    }

    // Week 4: opgeslagen game ophalen via GET
    public static async Task ToonOpgeslagenGame(HttpClient httpClient)
    {
        Console.Write("Vul je game-ID in: ");
        string invoer = Console.ReadLine()?.Trim() ?? "";

        // Game-ID controleren
        if (!int.TryParse(invoer, out int gameId) || gameId <= 0)
        {
            Console.WriteLine("Vul een geldig game-ID in.");
            return;
        }

        try
        {
            // Opgeslagen game ophalen via de API
            using HttpResponseMessage antwoord =
                await httpClient.GetAsync($"api/game/{gameId}");

            // Game bestaat niet
            if ((int)antwoord.StatusCode == 404)
            {
                Console.WriteLine("Deze game bestaat niet.");
                return;
            }

            // Andere fout
            if (!antwoord.IsSuccessStatusCode)
            {
                Console.WriteLine(
                    "Ophalen van de game is mislukt."
                );
                return;
            }

            // JSON omzetten naar een DTO
            GameResponseDto? game =
                await antwoord.Content.ReadFromJsonAsync<GameResponseDto>();

            if (game == null)
            {
                Console.WriteLine("Geen game gevonden.");
                return;
            }

            // Opgeslagen gegevens tonen
            Console.WriteLine();
            Console.WriteLine("================================");
            Console.WriteLine("         OPGESLAGEN GAME");
            Console.WriteLine("================================");
            Console.WriteLine($"Game-ID: {game.Id}");
            Console.WriteLine($"Speler: {game.PlayerName}");
            Console.WriteLine($"Locatie: {game.CurrentLocation}");
            Console.WriteLine($"Level: {game.CurrentLevel}");
            Console.WriteLine($"Ruimte: {game.CurrentRoomType}");
            Console.WriteLine(
                $"Gezondheid: {game.Health}/{game.MaxHealth}"
            );
            Console.WriteLine($"Score: {game.Score} punten");
            Console.WriteLine($"Levens: {game.Lives}");
            Console.WriteLine($"Huidige vraag: {game.CurrentQuestion}");
            Console.WriteLine(
                $"Joker: {(game.JokerUsed ? "Gebruikt" : "Beschikbaar")}"
            );
            Console.WriteLine("================================");

            // Afgelopen game mag niet verder spelen
            if (game.IsFinished ||
                game.Lives <= 0 ||
                game.CurrentQuestion > 10)
            {
                Console.WriteLine(
                    "Dit spel is afgelopen en kan niet worden hervat."
                );
                return;
            }

            // Speler kan de quiz hervatten
            Console.Write("Wil je verder spelen? (j/n): ");

            string keuze =
                Console.ReadLine()?.Trim().ToLowerInvariant() ?? "";

            if (keuze == "j")
            {
                await QuizActies.SpeelQuiz(httpClient, game);
            }
            else
            {
                Console.WriteLine("Terug naar het hoofdmenu.");
            }
        }
        catch (HttpRequestException)
        {
            Console.WriteLine("Kan geen verbinding maken met de API.");
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("De API reageert niet op tijd.");
        }
        catch (JsonException)
        {
            Console.WriteLine("Ongeldig antwoord van de API.");
        }
    }
}
