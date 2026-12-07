
namespace Game.Api.Models;

// Gegevens die de console naar de API stuurt
public class StartGameRequest
{
    public required string PlayerName { get; set; }
}

// Gegevens die de API terugstuurt naar de console
public class GameResponse
{
    public int Id { get; set; }

    public string PlayerName { get; set; } = "";

    public string CurrentLocation { get; set; } = "";

    public string Message { get; set; } = "";

    // Gegevens om de quiz later te hervatten
    public int Score { get; set; }

    public int Lives { get; set; }

    public int CurrentQuestion { get; set; }

    public bool JokerUsed { get; set; }
}
// Week 4: voortgang van een game opslaan
public class UpdateGameRequest
{
    public int Score { get; set; }
    public int Lives { get; set; }
    public int CurrentQuestion { get; set; }
    public bool JokerUsed { get; set; }
}