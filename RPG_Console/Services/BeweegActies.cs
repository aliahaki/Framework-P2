
using System.Net.Http.Json;
using System.Text.Json;

namespace RPG_Console;

public static class BeweegActies
{
    // Week 5: bewegen naar het volgende level via POST
    public static async Task BeweegNaarVolgendLevel(
        HttpClient httpClient)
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
            // Console stuurt alleen het game-ID en de actie
            // De API bepaalt het level en de gezondheid
            using HttpResponseMessage antwoord =
                await httpClient.PostAsync(
                    $"api/game/{gameId}/move",
                    null
                );

            // Onbekende game
            if ((int)antwoord.StatusCode == 404)
            {
                Console.WriteLine("Deze game bestaat niet.");
                return;
            }

            // Game is afgelopen
            if ((int)antwoord.StatusCode == 409)
            {
                Console.WriteLine(
                    "Deze game is al afgelopen. Bewegen mag niet meer."
                );
                return;
            }

            // Andere fout
            if (!antwoord.IsSuccessStatusCode)
            {
                Console.WriteLine(
                    $"Bewegen mislukt. HTTP {(int)antwoord.StatusCode}."
                );
                return;
            }

            // JSON omzetten naar een DTO
            GameResponseDto? game =
                await antwoord.Content.ReadFromJsonAsync<GameResponseDto>();

            if (game == null)
            {
                Console.WriteLine("Geen spelgegevens ontvangen.");
                return;
            }

            // Nieuwe speltoestand tonen
            Console.WriteLine();
            Console.WriteLine("================================");
            Console.WriteLine("          VOLGEND LEVEL");
            Console.WriteLine("================================");
            Console.WriteLine($"Speler: {game.PlayerName}");
            Console.WriteLine($"Level: {game.CurrentLevel}");
            Console.WriteLine($"Ruimte: {game.CurrentRoomType}");
            Console.WriteLine($"Locatie: {game.CurrentLocation}");
            Console.WriteLine(
                $"Gezondheid: {game.Health}/{game.MaxHealth}"
            );
            Console.WriteLine(game.Message);

            // Controleren of het spel afgelopen is
            if (game.IsFinished)
            {
                Console.WriteLine();

                Console.WriteLine(
                    game.IsWon ? "SPEL GEWONNEN!" : "GAME OVER!"
                );
            }

            Console.WriteLine("================================");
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
