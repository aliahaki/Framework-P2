
using System.Net.Http.Json;
using System.Text.Json;
using System.Linq;

namespace RPG_Console;

public static class QuizActies
{
    // Week 4: quiz spelen of een opgeslagen quiz hervatten
    public static async Task SpeelQuiz(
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

        // Spelgegevens ophalen uit MySQL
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

                // Voortgang opslaan na elke vraag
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

    // Week 4: quizvoortgang opslaan via PUT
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
}
