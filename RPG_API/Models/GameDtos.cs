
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

    // Quiz Challenge
    public int Score { get; set; }

    public int Lives { get; set; }

    public int CurrentQuestion { get; set; }

    public bool JokerUsed { get; set; }

    // Week 5: bewegen en gezondheid
    public int CurrentLevel { get; set; }

    public string CurrentRoomType { get; set; } = "";

    public int Health { get; set; }

    public int MaxHealth { get; set; }

    public bool IsFinished { get; set; }

    public bool IsWon { get; set; }
}

// Week 4: voortgang van een game opslaan
public class UpdateGameRequest
{
    public int Score { get; set; }

    public int Lives { get; set; }

    public int CurrentQuestion { get; set; }

    public bool JokerUsed { get; set; }
}
