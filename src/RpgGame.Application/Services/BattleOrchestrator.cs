using RpgGame.Application.DTOs;
using RpgGame.Application.Interfaces;
using RpgGame.Domain.AI;
using RpgGame.Domain.Battle;
using RpgGame.Domain.Enemy;
using RpgGame.Domain.Job;
using RpgGame.Domain.Player;
using RpgGame.Domain.Shared;

namespace RpgGame.Application.Services;

public class BattleStateDto
{
    public bool IsOver { get; init; }
    public bool IsVictory { get; init; }
    public int PlayerHp { get; init; }
    public int PlayerMaxHp { get; init; }
    public int PlayerX { get; init; }
    public int PlayerY { get; init; }
    public int PlayerGold { get; init; }
    public string PlayerName { get; init; } = "";
    public int MapSize { get; init; }
    public List<(int x, int y, CellType cell)> Cells { get; init; } = new();
    public List<(Guid id, string name, int x, int y, int hp, int maxHp)> EnemyInfos { get; init; } = new();
    public IReadOnlyList<string> Log { get; init; } = new List<string>();
}

public class BattleOrchestrator
{
    private readonly Battle _battle;
    private readonly JobConfig _job;
    private readonly EnemyAI _ai = new();
    private readonly int _playerGold;

    public BattleOrchestrator(Player player, List<EnemyTemplate> templates)
    {
        _job = JobRegistry.Get(player.JobName);
        _playerGold = player.Gold;
        _battle = new Battle(Guid.NewGuid(), player.Name, player.Stats, templates);
    }

    public BattleStateDto GetState() => MapState();

    public List<(int x, int y)> GetValidMoves() => _battle.GetValidMoves(_job);

    public List<(Guid id, string name, int x, int y)> GetAttackTargets()
        => _battle.GetAttackTargets(_job)
            .Select(e => (e.Id, e.Name, e.X, e.Y))
            .ToList();

    public bool MovePlayer(int x, int y)
    {
        bool ok = _battle.MovePlayer(x, y, _job);
        return ok;
    }

    public bool AttackTarget(Guid targetId) => _battle.PlayerAttack(targetId);

    public void ExecuteEnemyTurns() => _battle.ExecuteEnemyTurns(_ai);

    public void Flee() => _battle.PlayerFlee();

    public int HealPlayer(int amount) => _battle.HealPlayer(amount);

    public BattleResultDto GetResult() => new()
    {
        IsVictory = _battle.IsVictory,
        HasFled = _battle.HasFled,
        GoldEarned = _battle.GoldEarned,
        ExpEarned = _battle.ExpEarned
    };

    private BattleStateDto MapState()
    {
        var cells = new List<(int, int, CellType)>();
        for (int x = 0; x < Battle.MapSize; x++)
            for (int y = 0; y < Battle.MapSize; y++)
                cells.Add((x, y, _battle.Map.Get(x, y)));

        return new BattleStateDto
        {
            IsOver = _battle.IsOver,
            IsVictory = _battle.IsVictory,
            PlayerHp = _battle.PlayerCombatant.Stats.Hp,
            PlayerMaxHp = _battle.PlayerCombatant.Stats.MaxHp,
            PlayerX = _battle.PlayerCombatant.X,
            PlayerY = _battle.PlayerCombatant.Y,
            PlayerName = _battle.PlayerCombatant.Name,
            PlayerGold = _playerGold,
            MapSize = Battle.MapSize,
            Cells = cells,
            EnemyInfos = _battle.Enemies
                .Select(e => (e.Id, e.Name, e.X, e.Y, e.Stats.Hp, e.Stats.MaxHp))
                .ToList(),
            Log = _battle.Log
        };
    }
}
