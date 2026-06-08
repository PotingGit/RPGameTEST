using RpgGame.Domain.Battle;
using RpgGame.Domain.Enemy;
using RpgGame.Domain.Job;
using RpgGame.Domain.Shared;

namespace RpgGame.Tests.BattleTests;

public class BattleMoveAndLogTests
{
    private static Battle CreateBattle(int enemyHp = 200)
    {
        var playerStats = new UnitStats { MaxHp = 100, Hp = 100, PhysicalAtk = 10, PhysicalDef = 5 };
        var templates = new List<EnemyTemplate>
        {
            new() { Name = "Slime", Count = 1, DropGold = 10, DropExp = 10,
                Stats = new UnitStats { MaxHp = enemyHp, Hp = enemyHp, PhysicalAtk = 5, PhysicalDef = 0 } }
        };
        return new Battle(Guid.NewGuid(), "Hero", playerStats, templates);
    }

    [Fact]
    public void MovePlayer_ValidTarget_ReturnsTrue()
    {
        var battle = CreateBattle();
        var job = JobRegistry.Get("村民");
        var validMoves = battle.GetValidMoves(job);
        var (tx, ty) = validMoves[0];

        var result = battle.MovePlayer(tx, ty, job);

        Assert.True(result);
    }

    [Fact]
    public void MovePlayer_OccupiedByEnemy_ReturnsFalse()
    {
        var battle = CreateBattle();
        var job = JobRegistry.Get("村民");
        battle.Map.Occupy(1, 0, CellType.Enemy);

        var result = battle.MovePlayer(1, 0, job);

        Assert.False(result);
    }

    [Fact]
    public void MovePlayer_OutOfMoveRange_ReturnsFalse()
    {
        var battle = CreateBattle();
        var job = JobRegistry.Get("村民");

        var result = battle.MovePlayer(3, 0, job);

        Assert.False(result);
    }

    [Fact]
    public void Log_AfterPlayerAttack_NewestEntryIsAtIndex0()
    {
        var battle = CreateBattle(enemyHp: 200);
        var enemy = battle.Enemies[0];

        battle.PlayerAttack(enemy.Id);

        Assert.Contains(enemy.Name, battle.Log[0]);
    }

    [Fact]
    public void Log_MultipleActions_OrderIsNewestFirst()
    {
        var battle = CreateBattle(enemyHp: 200);
        var job = JobRegistry.Get("村民");
        var validMoves = battle.GetValidMoves(job);
        var (tx, ty) = validMoves[0];

        battle.MovePlayer(tx, ty, job);
        battle.PlayerAttack(battle.Enemies[0].Id);

        Assert.Contains("攻擊", battle.Log[0]);
        Assert.Contains("移動", battle.Log[1]);
    }
}
