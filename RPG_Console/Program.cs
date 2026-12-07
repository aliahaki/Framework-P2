
using System.Net.Http.Json;
using System.Text.Json;
using System.Linq;

namespace RPG_Console;

public class Program
{
    public static async Task Main(string[] args)
    {
        // Eén HttpClient voor alle API-verzoeken
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5193/"),
            Timeout = TimeSpan.FromSeconds(15)
        };

        await ToonApiStatus(httpClient);

        bool programmaActief = true;

        while (programmaActief)
        {
            ToonMenu();

            Console.Write("Maak je keuze: ");
            string keuze = Console.ReadLine()?.Trim() ?? "";

            Console.WriteLine();

            switch (keuze)
            {
                case "1":
                    await StartNieuwSpel(httpClient);
                    break;

                case "2":
                    Console.WriteLine("Bedankt voor het spelen!");
                    programmaActief = false;
                    break;

                case "3":
                    await ToonSpelInformatie(httpClient);
                    break;

                case "4":
                    await ToonOpgeslagenGame(httpClient);
                    break;

                case "5":
                    await BeweegNaarVolgendLevel(httpClient);
                    break;

                default:
                    Console.WriteLine("Kies 1, 2, 3, 4 of 5.");
                    break;
            }

            Console.WriteLine();
        }
    }

    // Hoofdmenu
    private static void ToonMenu()
    {
        Console.WriteLine("================================");
        Console.WriteLine("         QUIZ CHALLENGE");
        Console.WriteLine("================================");
        Console.WriteLine("1. Nieuw spel");
        Console.WriteLine("2. Afsluiten");
        Console.WriteLine("3. Spelinformatie");
        Console.WriteLine("4. Opgeslagen game ophalen");
        Console.WriteLine("5. Naar volgend level bewegen");
        Console.WriteLine("================================");
    }

    // Week 3 en 4: nieuw spel starten via POST
    private static async Task StartNieuwSpel(HttpClient httpClient)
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

        Console.WriteLine();
        Console.WriteLine(nieuwSpel.Message);
        Console.WriteLine($"Spel-ID: {nieuwSpel.Id}");
        Console.WriteLine($"Locatie: {nieuwSpel.CurrentLocation}");

        // Quiz starten met de opgeslagen gegevens
        await SpeelQuiz(httpClient, nieuwSpel);
    }

    // Week 4: quiz spelen of een opgeslagen quiz hervatten
    private static async Task SpeelQuiz(
        HttpClient httpClient,
        GameResponseDto game)
    {
        List<QuizVraagDto>? vragen;

        try
        {
            // Quizvragen ophalen vanuit de API
            vragen =
                await httpClient.GetFromJsonAsync<List<QuizVraagDto>>(
                    "api/game/vragen"
                );
        }
        catch (HttpRequestException)
        {
            Console.WriteLine("Kan de quizvragen niet ophalen.");
            return;
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("De API reageert niet op tijd.");
            return;
        }
        catch (JsonException)
        {
            Console.WriteLine("Ongeldige quizvragen ontvangen.");
            return;
        }

        if (vragen == null || vragen.Count == 0)
        {
            Console.WriteLine("Er zijn geen vragen gevonden.");
            return;
        }

        // Dezelfde vraagvolgorde bij hetzelfde game-ID
        Random willekeurig = new Random(game.Id);

        vragen = vragen
            .OrderBy(vraag => willekeurig.Next())
            .ToList();

        // Gegevens ophalen uit MySQL
        int score = game.Score;
        int levens = game.Lives;
        bool jokerGebruikt = game.JokerUsed;

        int startVraag = game.CurrentQuestion - 1;
        int beantwoordeVragen = startVraag;

        // Geen nieuwe acties bij een afgelopen game
        if (game.IsFinished ||
            levens <= 0 ||
            startVraag >= vragen.Count)
        {
            Console.WriteLine("Deze game is al afgelopen.");
            Console.WriteLine($"Eindscore: {score} punten");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Je krijgt 10 punten per goed antwoord.");
        Console.WriteLine("Bij een fout antwoord verlies je 1 leven.");
        Console.WriteLine("Je hebt 1 joker.");
        Console.WriteLine("Typ 0 om terug te gaan naar het menu.");

        // Beginnen bij de opgeslagen vraag
        for (int i = startVraag; i < vragen.Count && levens > 0; i++)
        {
            QuizVraagDto vraag = vragen[i];

            HashSet<int> verwijderdeAntwoorden = new();
            bool vraagBeantwoord = false;

            while (!vraagBeantwoord)
            {
                Console.WriteLine();
                Console.WriteLine("================================");
                Console.WriteLine($"Speler: {game.PlayerName}");
                Console.WriteLine($"Score: {score} punten");
                Console.WriteLine($"Levens: {levens}");
                Console.WriteLine(
                    $"Joker: {(jokerGebruikt ? "Gebruikt" : "Beschikbaar")}"
                );
                Console.WriteLine("================================");

                Console.WriteLine($"Vraag {i + 1} van {vragen.Count}");
                Console.WriteLine(vraag.Vraag);
                Console.WriteLine();

                // Antwoordmogelijkheden tonen
                for (int nummer = 1; nummer <= vraag.Antwoorden.Length; nummer++)
                {
                    if (verwijderdeAntwoorden.Contains(nummer))
                    {
                        Console.WriteLine($"{nummer}. [Weggehaald]");
                    }
                    else
                    {
                        Console.WriteLine(
                            $"{nummer}. {vraag.Antwoorden[nummer - 1]}"
                        );
                    }
                }

                Console.WriteLine();
                Console.Write("Antwoord (1-4, J = joker, 0 = menu): ");

                string invoer =
                    Console.ReadLine()?.Trim().ToUpperInvariant() ?? "0";

                // Terug naar hoofdmenu
                if (invoer == "0")
                {
                    Console.WriteLine(
                        "Je voortgang is opgeslagen in MySQL."
                    );
                    Console.WriteLine(
                        $"Onthoud je game-ID: {game.Id}"
                    );
                    return;
                }

                // Joker gebruiken
                if (invoer == "J")
                {
                    if (jokerGebruikt)
                    {
                        Console.WriteLine(
                            "Je hebt je joker al gebruikt!"
                        );
                        continue;
                    }

                    // Joker meteen opslaan in MySQL
                    bool opgeslagen = await SlaVoortgangOp(
                        httpClient,
                        game.Id,
                        score,
                        levens,
                        i + 1,
                        true
                    );

                    if (!opgeslagen)
                    {
                        Console.WriteLine(
                            "De quiz is gestopt. Probeer later opnieuw."
                        );
                        return;
                    }

                    jokerGebruikt = true;

                    // Twee verkeerde antwoorden weghalen
                    int[] fouteAntwoorden = Enumerable.Range(1, 4)
                        .Where(nummer => nummer != vraag.JuistAntwoord)
                        .OrderBy(nummer => Random.Shared.Next())
                        .Take(2)
                        .ToArray();

                    verwijderdeAntwoorden.UnionWith(fouteAntwoorden);

                    Console.WriteLine();
                    Console.WriteLine("JOKER GEBRUIKT!");
                    Console.WriteLine(
                        "Twee foute antwoorden zijn weggehaald."
                    );

                    continue;
                }

                // Antwoord controleren
                if (!int.TryParse(invoer, out int antwoord) ||
                    antwoord < 1 ||
                    antwoord > 4)
                {
                    Console.WriteLine("Kies 1, 2, 3 of 4.");
                    continue;
                }

                if (verwijderdeAntwoorden.Contains(antwoord))
                {
                    Console.WriteLine("Dit antwoord is weggehaald!");
                    continue;
                }

                // Nieuwe score en levens berekenen
                int nieuweScore = score;
                int nieuweLevens = levens;

                if (antwoord == vraag.JuistAntwoord)
                {
                    nieuweScore += 10;
                }
                else
                {
                    nieuweLevens--;
                }

                // Week 4: voortgang opslaan na elke vraag
                bool gelukt = await SlaVoortgangOp(
                    httpClient,
                    game.Id,
                    nieuweScore,
                    nieuweLevens,
                    i + 2,
                    jokerGebruikt
                );

                if (!gelukt)
                {
                    Console.WriteLine(
                        "Je antwoord is niet opgeslagen."
                    );
                    Console.WriteLine(
                        "Je kunt later opnieuw proberen."
                    );
                    return;
                }

                score = nieuweScore;
                levens = nieuweLevens;

                if (antwoord == vraag.JuistAntwoord)
                {
                    Console.WriteLine();
                    Console.WriteLine("GOED GEDAAN! +10 punten!");
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("HELAAS, FOUT ANTWOORD!");
                    Console.WriteLine("Je verliest 1 leven.");

                    Console.WriteLine(
                        $"Het juiste antwoord was: " +
                        $"{vraag.Antwoorden[vraag.JuistAntwoord - 1]}"
                    );
                }

                beantwoordeVragen++;
                vraagBeantwoord = true;
            }
        }

        // Eindresultaat
        Console.WriteLine();
        Console.WriteLine("================================");
        Console.WriteLine("          EINDSCORE");
        Console.WriteLine("================================");
        Console.WriteLine($"Speler: {game.PlayerName}");
        Console.WriteLine($"Game-ID: {game.Id}");
        Console.WriteLine($"Vragen beantwoord: {beantwoordeVragen}");
        Console.WriteLine($"Score: {score} punten");
        Console.WriteLine($"Levens over: {levens}");

        if (levens == 0)
        {
            Console.WriteLine("GAME OVER!");
            Console.WriteLine("Je hebt geen levens meer.");
        }
        else if (score == vragen.Count * 10)
        {
            Console.WriteLine("PERFECTE SCORE!");
            Console.WriteLine("Je hebt alle vragen goed!");
        }
        else
        {
            Console.WriteLine("GOED GESPEELD!");
            Console.WriteLine("Je hebt de quiz afgerond!");
        }

        Console.WriteLine(
            "Je eindresultaat is opgeslagen in MySQL."
        );
        Console.WriteLine("================================");
    }

    // Week 4: spelvoortgang opslaan via PUT
    private static async Task<bool> SlaVoortgangOp(
        HttpClient httpClient,
        int gameId,
        int score,
        int levens,
        int huidigeVraag,
        bool jokerGebruikt)
    {
        try
        {
            // Nieuwe spelgegevens naar de API sturen
            using HttpResponseMessage antwoord =
                await httpClient.PutAsJsonAsync(
                    $"api/game/{gameId}",
                    new UpdateGameRequestDto(
                        score,
                        levens,
                        huidigeVraag,
                        jokerGebruikt
                    )
                );

            if (!antwoord.IsSuccessStatusCode)
            {
                Console.WriteLine(
                    $"Opslaan mislukt. HTTP {(int)antwoord.StatusCode}."
                );
                return false;
            }

            return true;
        }
        catch (HttpRequestException)
        {
            Console.WriteLine(
                "Kan geen verbinding maken met de API."
            );
            return false;
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine(
                "De API reageert niet op tijd."
            );
            return false;
        }
    }

    // Week 4: opgeslagen game ophalen via GET
    private static async Task ToonOpgeslagenGame(HttpClient httpClient)
    {
        Console.Write("Vul je game-ID in: ");
        string invoer = Console.ReadLine()?.Trim() ?? "";

        if (!int.TryParse(invoer, out int gameId) || gameId <= 0)
        {
            Console.WriteLine("Vul een geldig game-ID in.");
            return;
        }

        try
        {
            // Game ophalen via de API
            using HttpResponseMessage antwoord =
                await httpClient.GetAsync($"api/game/{gameId}");

            if ((int)antwoord.StatusCode == 404)
            {
                Console.WriteLine("Deze game bestaat niet.");
                return;
            }

            if (!antwoord.IsSuccessStatusCode)
            {
                Console.WriteLine(
                    "Ophalen van de game is mislukt."
                );
                return;
            }

            GameResponseDto? game =
                await antwoord.Content.ReadFromJsonAsync<GameResponseDto>();

            if (game == null)
            {
                Console.WriteLine("Geen game gevonden.");
                return;
            }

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

            // Een afgelopen game kan bekeken worden,
            // maar niet meer gespeeld worden
            if (game.IsFinished ||
                game.Lives <= 0 ||
                game.CurrentQuestion > 10)
            {
                Console.WriteLine(
                    "Dit spel is afgelopen en kan niet worden hervat."
                );
                return;
            }

            Console.Write("Wil je verder spelen? (j/n): ");

            string keuze =
                Console.ReadLine()?.Trim().ToLowerInvariant() ?? "";

            if (keuze == "j")
            {
                await SpeelQuiz(httpClient, game);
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

    // Week 5: bewegen naar het volgende level via POST
    private static async Task BeweegNaarVolgendLevel(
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
            // Console verstuurt alleen het game-ID en de actie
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

            if (!antwoord.IsSuccessStatusCode)
            {
                Console.WriteLine(
                    $"Bewegen mislukt. HTTP {(int)antwoord.StatusCode}."
                );
                return;
            }

            // Response van de API ophalen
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

    // Status ophalen via GET
    private static async Task ToonApiStatus(HttpClient httpClient)
    {
        try
        {
            StatusDto? status =
                await httpClient.GetFromJsonAsync<StatusDto>(
                    "api/game/status"
                );

            Console.WriteLine($"API-status: {status?.Message}");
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

    // Spelinformatie ophalen via GET
    private static async Task ToonSpelInformatie(HttpClient httpClient)
    {
        try
        {
            SpelInfoDto? informatie =
                await httpClient.GetFromJsonAsync<SpelInfoDto>(
                    "api/game/info"
                );

            if (informatie == null)
            {
                Console.WriteLine("Geen spelinformatie gevonden.");
                return;
            }

            Console.WriteLine("===== SPELINFORMATIE =====");
            Console.WriteLine($"Titel: {informatie.Titel}");
            Console.WriteLine($"Omschrijving: {informatie.Omschrijving}");
            Console.WriteLine($"Aantal vragen: {informatie.AantalVragen}");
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

// DTO's voor communicatie met de API

public record StatusDto(string Message);

public record SpelInfoDto(
    string Titel,
    string Omschrijving,
    int AantalVragen
);

public record QuizVraagDto(
    int Id,
    string Vraag,
    string[] Antwoorden,
    int JuistAntwoord
);

// Nieuw spel starten
public record StartGameRequestDto(string PlayerName);

// Gegevens terugkrijgen vanuit de API
public record GameResponseDto(
    int Id,
    string CurrentLocation,
    string Message,
    string PlayerName,
    int Score,
    int Lives,
    int CurrentQuestion,
    bool JokerUsed,

    // Week 5: level, ruimte en gezondheid
    int CurrentLevel,
    string CurrentRoomType,
    int Health,
    int MaxHealth,
    bool IsFinished,
    bool IsWon
);

// Week 4: quizvoortgang versturen
public record UpdateGameRequestDto(
    int Score,
    int Lives,
    int CurrentQuestion,
    bool JokerUsed
);
