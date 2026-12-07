
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Game.Domain.Entities;

public class Game
{
    [Key]
    public int Id { get; set; }

    // Koppeling met de speler
    [ForeignKey(nameof(Player))]
    public int PlayerId { get; set; }

    public virtual Player Player { get; set; } = null!;

    public string CurrentLocation { get; set; } = "Quizzaal";

    public int CurrentLevel { get; set; } = 1;

    public bool IsFinished { get; set; }

    public bool IsWon { get; set; }

    // Extra gegevens voor Quiz Challenge
    public int Score { get; set; } = 0;

    public int Lives { get; set; } = 3;

    public int CurrentQuestion { get; set; } = 1;

    public bool JokerUsed { get; set; } = false;
}
