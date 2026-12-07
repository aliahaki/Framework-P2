
using Microsoft.EntityFrameworkCore;
using Game.Domain.Entities;
using GameEntity = Game.Domain.Entities.Game;

namespace Game.Domain;

public class GameDbContext : DbContext
{
    // Verbinding met de database
    public GameDbContext(DbContextOptions<GameDbContext> options)
        : base(options)
    {
    }

    // Tabellen in MySQL
    public DbSet<GameEntity> Games { get; set; } = null!;

    public DbSet<Player> Players { get; set; } = null!;
}
