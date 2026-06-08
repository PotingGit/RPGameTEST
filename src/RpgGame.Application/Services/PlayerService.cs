using RpgGame.Application.DTOs;
using RpgGame.Application.Interfaces;
using RpgGame.Domain.Job;
using RpgGame.Domain.Player;
using RpgGame.Domain.Shared;

namespace RpgGame.Application.Services;

public class PlayerService(IPlayerRepository repo)
{
    public async Task<Player> GetOrCreateDefaultAsync()
    {
        var player = await repo.GetDefaultAsync();
        if (player != null) return player;

        var job = JobRegistry.Get("村民");
        var stats = new UnitStats
        {
            MaxHp = 100, Hp = 100,
            PhysicalAtk = job.BaseAtk,
            PhysicalDef = 5,
            AttackRange = job.Attack.Range
        };
        var newPlayer = new Player(Guid.NewGuid(), "勇者", job.Name, stats);
        await repo.AddAsync(newPlayer);
        return newPlayer;
    }

    public async Task<PlayerInfoDto> GetInfoAsync(Guid playerId)
    {
        var p = await repo.GetByIdAsync(playerId) ?? throw new InvalidOperationException("Player not found");
        return ToDto(p);
    }

    public async Task ApplyBattleResultAsync(Guid playerId, BattleResultDto result)
    {
        var p = await repo.GetByIdAsync(playerId) ?? throw new InvalidOperationException();
        if (result.IsVictory)
        {
            p.AddGold(result.GoldEarned);
            p.GainExp(result.ExpEarned);
            p.UnlockNextLevel(result.LevelNumber);
        }
        p.RestoreHp();
        await repo.SaveAsync(p);
    }

    public static PlayerInfoDto ToDto(Player p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Level = p.Level,
        CurrentExp = p.CurrentExp,
        NextLevelExp = p.Level * 100,
        Gold = p.Gold,
        JobName = p.JobName,
        Hp = p.Stats.Hp,
        MaxHp = p.Stats.MaxHp,
        Atk = p.Stats.PhysicalAtk,
        Def = p.Stats.PhysicalDef,
        AttackRange = p.Stats.AttackRange,
        MaxUnlockedLevel = p.MaxUnlockedLevel,
        CanChangeJob = p.CanChangeJob
    };
}
