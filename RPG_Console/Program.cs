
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

        // API-status controleren
        await InfoActies.ToonApiStatus(httpClient);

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
                    await SpelActies.StartNieuwSpel(httpClient);
                    break;

                case "2":
                    Console.WriteLine("Bedankt voor het spelen!");
                    programmaActief = false;
                    break;

                case "3":
                    await InfoActies.ToonSpelInformatie(httpClient);
                    break;

                case "4":
                    await SpelActies.ToonOpgeslagenGame(httpClient);
                    break;

                case "5":
                    await BeweegActies.BeweegNaarVolgendLevel(httpClient);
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
}
