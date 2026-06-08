using Microsoft.EntityFrameworkCore;
using RpgGame.Application.Interfaces;
using RpgGame.Domain.Player;
using RpgGame.Infrastructure.Persistence;

namespace RpgGame.Infrastructure.Repositories;

public class PlayerRepository(RpgDbContext db) : IPlayerRepository
{
    public async Task<Player?> GetByIdAsync(Guid id)
    {
        // AsNoTracking：不讓 EF Core 追蹤這些物件，避免 SaveAsync 時衝突
        var player = await db.Players.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (player == null) return null;
        var slots = await db.InventorySlots.AsNoTracking().Where(s => s.PlayerId == id).ToListAsync();
        player.LoadInventory(slots);
        return player;
    }

    public async Task<Player?> GetDefaultAsync()
    {
        var player = await db.Players.AsNoTracking().FirstOrDefaultAsync();
        if (player == null) return null;
        var slots = await db.InventorySlots.AsNoTracking().Where(s => s.PlayerId == player.Id).ToListAsync();
        player.LoadInventory(slots);
        return player;
    }

    public async Task SaveAsync(Player player)
    {
        // ExecuteUpdateAsync 直接 SQL UPDATE，完全繞過 ChangeTracker，解決 OwnsOne 不更新問題
        await db.Players.Where(p => p.Id == player.Id).ExecuteUpdateAsync(s => s
            .SetProperty(p => p.Name, player.Name)
            .SetProperty(p => p.Level, player.Level)
            .SetProperty(p => p.CurrentExp, player.CurrentExp)
            .SetProperty(p => p.Gold, player.Gold)
            .SetProperty(p => p.JobName, player.JobName)
            .SetProperty(p => p.MaxUnlockedLevel, player.MaxUnlockedLevel)
            .SetProperty(p => p.Stats.MaxHp, player.Stats.MaxHp)
            .SetProperty(p => p.Stats.Hp, player.Stats.Hp)
            .SetProperty(p => p.Stats.PhysicalAtk, player.Stats.PhysicalAtk)
            .SetProperty(p => p.Stats.PhysicalDef, player.Stats.PhysicalDef)
            .SetProperty(p => p.Stats.MagicAtk, player.Stats.MagicAtk)
            .SetProperty(p => p.Stats.MagicDef, player.Stats.MagicDef)
            .SetProperty(p => p.Stats.AttackRange, player.Stats.AttackRange)
        );

        await db.InventorySlots
            .Where(s => s.PlayerId == player.Id)
            .ExecuteDeleteAsync();

        foreach (var slot in player.Inventory)
            db.Entry(slot).State = EntityState.Added;

        await db.SaveChangesAsync();

        foreach (var slot in player.Inventory)
            db.Entry(slot).State = EntityState.Detached;
    }

    public async Task AddAsync(Player player)
    {
        await db.Players.AddAsync(player);
        await db.SaveChangesAsync();
    }

    public async Task<bool> ExistsAnyAsync()
        => await db.Players.AnyAsync();

    public async Task DeleteAllAsync()
    {
        await db.InventorySlots.ExecuteDeleteAsync();
        await db.Players.ExecuteDeleteAsync();
    }
}
