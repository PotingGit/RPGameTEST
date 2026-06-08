using Microsoft.EntityFrameworkCore;
using RpgGame.Domain.Item;
using RpgGame.Domain.Player;

namespace RpgGame.Infrastructure.Persistence;

public class RpgDbContext(DbContextOptions<RpgDbContext> options) : DbContext(options)
{
    public DbSet<Player> Players => Set<Player>();
    public DbSet<InventorySlot> InventorySlots => Set<InventorySlot>();
    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RpgDbContext).Assembly);
    }
}
