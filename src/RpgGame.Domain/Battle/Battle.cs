using RpgGame.Domain.AI;
using RpgGame.Domain.Enemy;
using RpgGame.Domain.Job;
using RpgGame.Domain.SeedWork;
using RpgGame.Domain.Shared;

namespace RpgGame.Domain.Battle;

public class Battle : AggregateRoot<Guid>
{
    public const int MapSize = 5;
    public const int LogCapacity = 10;

    public BattleMap Map { get; private set; }
    public Combatant PlayerCombatant { get; private set; }

    private readonly List<Combatant> _enemies = new();
    public IReadOnlyList<Combatant> Enemies => _enemies.AsReadOnly();

    private readonly List<string> _log = new();
    public IReadOnlyList<string> Log => _log.AsReadOnly();

    public int GoldEarned { get; private set; }
    public int ExpEarned { get; private set; }
    public bool HasFled { get; private set; }
    public bool IsOver => PlayerCombatant.Stats.Hp <= 0 || !_enemies.Any() || HasFled;
    public bool IsVictory => IsOver && PlayerCombatant.Stats.Hp > 0 && !HasFled;

    public Battle(
        Guid id,
        string playerName,
        UnitStats playerStats,
        List<EnemyTemplate> templates)
    {
        Id = id;
        Map = new BattleMap(MapSize);

        PlayerCombatant = new Combatant(Guid.NewGuid(), playerName, playerStats.Clone(), 0, 0, false);
        Map.Occupy(0, 0, CellType.Player);

        var rnd = new Random();
        foreach (var tpl in templates)
        {
            for (int i = 0; i < tpl.Count; i++)
            {
                int x, y;
                int attempts = 0;
                do { x = rnd.Next(1, MapSize); y = rnd.Next(0, MapSize); attempts++; }
                while (Map.IsOccupied(x, y) && attempts < 50);

                if (Map.IsOccupied(x, y)) continue;

                var enemy = new Combatant(Guid.NewGuid(), tpl.Name, tpl.Stats.Clone(), x, y, true);
                enemy.SetDrops(tpl.DropGold, tpl.DropExp);
                _enemies.Add(enemy);
                Map.Occupy(x, y, CellType.Enemy);
            }
        }
    }

    // --- 玩家行動 ---

    public List<(int x, int y)> GetValidMoves(JobConfig job)
    {
        var result = new List<(int x, int y)>();
        foreach (var (dx, dy) in job.Movement.GetOffsets())
        {
            int nx = PlayerCombatant.X + dx;
            int ny = PlayerCombatant.Y + dy;
            if (Map.IsValidEmpty(nx, ny))
                result.Add((nx, ny));
        }
        return result;
    }

    public bool MovePlayer(int targetX, int targetY, JobConfig job)
    {
        if (!GetValidMoves(job).Contains((targetX, targetY))) return false;

        Map.Clear(PlayerCombatant.X, PlayerCombatant.Y);
        PlayerCombatant.MoveTo(targetX, targetY);
        Map.Occupy(targetX, targetY, CellType.Player);
        AddLog($"{PlayerCombatant.Name} 移動到 ({targetX},{targetY})");
        return true;
    }

    public List<Combatant> GetAttackTargets(JobConfig job)
        => _enemies.Where(e =>
            job.Attack.GetOffsets().Any(r =>
                PlayerCombatant.X + r.dx == e.X &&
                PlayerCombatant.Y + r.dy == e.Y)).ToList();

    public bool PlayerAttack(Guid targetId)
    {
        var target = _enemies.FirstOrDefault(e => e.Id == targetId);
        if (target == null) return false;

        int dmg = Math.Max(1, PlayerCombatant.Stats.PhysicalAtk - target.Stats.PhysicalDef);
        target.Stats.Hp -= dmg;
        AddLog($"{PlayerCombatant.Name} 攻擊 {target.Name}，造成 {dmg} 傷害");

        if (target.Stats.Hp <= 0)
        {
            GoldEarned += target.DropGold;
            ExpEarned += target.DropExp;
            Map.Clear(target.X, target.Y);
            _enemies.Remove(target);
            AddLog($"{target.Name} 被擊敗！(+{target.DropGold}G +{target.DropExp}Exp)");
        }
        return true;
    }

    public void PlayerFlee()
    {
        HasFled = true;
        AddLog($"{PlayerCombatant.Name} 逃走了！");
    }

    public int HealPlayer(int amount)
    {
        int healed = Math.Min(amount, PlayerCombatant.Stats.MaxHp - PlayerCombatant.Stats.Hp);
        PlayerCombatant.Stats.Hp += healed;
        AddLog($"{PlayerCombatant.Name} 使用道具，恢復 {healed} HP");
        return healed;
    }

    // --- 敵人回合 ---

    public void ExecuteEnemyTurns(EnemyAI ai)
    {
        foreach (var enemy in _enemies.ToList())
        {
            if (PlayerCombatant.Stats.Hp <= 0) break;
            ai.ExecuteTurn(enemy, PlayerCombatant, Map, AddLog);
        }
    }

    private void AddLog(string msg)
    {
        _log.Insert(0, msg);
        if (_log.Count > LogCapacity) _log.RemoveAt(_log.Count - 1);
    }
}
