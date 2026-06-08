using RpgGame.Domain.Battle;
using RpgGame.Domain.Enemy;
using RpgGame.Domain.Shared;

namespace RpgGame.Tests.BattleTests;

public class BattleStateTests
{
    private static Battle CreateBattle(int playerHp = 100, int enemyHp = 10)
    {
        var playerStats = new UnitStats { MaxHp = playerHp, Hp = playerHp, PhysicalAtk = 20, PhysicalDef = 5 };
        var templates = new List<EnemyTemplate>
        {
            new() { Name = "Slime", Count = 1, DropGold = 10, DropExp = 10,
                Stats = new UnitStats { MaxHp = enemyHp, Hp = enemyHp, PhysicalAtk = 5, PhysicalDef = 0 } }
        };
        return new Battle(Guid.NewGuid(), "Hero", playerStats, templates);
    }

    [Fact]
    public void IsOver_PlayerHpZero_ReturnsTrue()
    {
        var battle = CreateBattle();
        battle.PlayerCombatant.Stats.Hp = 0;
        Assert.True(battle.IsOver);
    }

    [Fact]
    public void IsOver_AllEnemiesDefeated_ReturnsTrue()
    {
        var battle = CreateBattle(enemyHp: 1);
        battle.PlayerAttack(battle.Enemies[0].Id);
        Assert.True(battle.IsOver);
    }

    [Fact]
    public void IsVictory_AllEnemiesDefeated_ReturnsTrue()
    {
        var battle = CreateBattle(enemyHp: 1);
        battle.PlayerAttack(battle.Enemies[0].Id);
        Assert.True(battle.IsVictory);
    }

    [Fact]
    public void IsVictory_PlayerDied_ReturnsFalse()
    {
        var battle = CreateBattle();
        battle.PlayerCombatant.Stats.Hp = 0;
        Assert.True(battle.IsOver);
        Assert.False(battle.IsVictory);
    }

    [Fact]
    public void PlayerFlee_SetsHasFleddTrue_IsOverTrue_IsVictoryFalse()
    {
        var battle = CreateBattle();
        battle.PlayerFlee();
        Assert.True(battle.HasFled);
        Assert.True(battle.IsOver);
        Assert.False(battle.IsVictory);
    }

    [Fact]
    public void HealPlayer_BelowMax_RestoresCorrectAmount()
    {
        var battle = CreateBattle(playerHp: 100);
        battle.PlayerCombatant.Stats.Hp = 60;
        int healed = battle.HealPlayer(20);
        Assert.Equal(20, healed);
        Assert.Equal(80, battle.PlayerCombatant.Stats.Hp);
    }

    [Fact]
    public void HealPlayer_AtMax_HealsZero()
    {
        var battle = CreateBattle(playerHp: 100); // Hp starts at MaxHp
        int healed = battle.HealPlayer(50);
        Assert.Equal(0, healed);
        Assert.Equal(100, battle.PlayerCombatant.Stats.Hp);
    }
}
