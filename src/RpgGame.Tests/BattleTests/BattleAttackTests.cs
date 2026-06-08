using RpgGame.Domain.Battle;
using RpgGame.Domain.Enemy;
using RpgGame.Domain.Shared;

namespace RpgGame.Tests.BattleTests;

public class BattleAttackTests
{
    private static Battle CreateBattle(
        int playerAtk = 15, int playerDef = 5,
        int enemyHp = 50, int enemyAtk = 8, int enemyDef = 3,
        int dropGold = 50, int dropExp = 30)
    {
        var playerStats = new UnitStats { MaxHp = 100, Hp = 100, PhysicalAtk = playerAtk, PhysicalDef = playerDef };
        var templates = new List<EnemyTemplate>
        {
            new() { Name = "Slime", Count = 1, DropGold = dropGold, DropExp = dropExp,
                Stats = new UnitStats { MaxHp = enemyHp, Hp = enemyHp, PhysicalAtk = enemyAtk, PhysicalDef = enemyDef } }
        };
        return new Battle(Guid.NewGuid(), "Hero", playerStats, templates);
    }

    [Fact]
    public void PlayerAttack_ValidTarget_DealsDamage()
    {
        var battle = CreateBattle(playerAtk: 15, enemyDef: 3, enemyHp: 100);
        var enemy = battle.Enemies[0];
        int before = enemy.Stats.Hp;
        battle.PlayerAttack(enemy.Id);
        int expectedDmg = Math.Max(1, 15 - 3);
        Assert.Equal(before - expectedDmg, enemy.Stats.Hp);
    }

    [Fact]
    public void PlayerAttack_KillsEnemy_AccumulatesGoldAndExp()
    {
        var battle = CreateBattle(playerAtk: 20, enemyDef: 0, enemyHp: 1, dropGold: 50, dropExp: 30);
        var enemyId = battle.Enemies[0].Id;
        battle.PlayerAttack(enemyId);
        Assert.Equal(50, battle.GoldEarned);
        Assert.Equal(30, battle.ExpEarned);
    }

    [Fact]
    public void PlayerAttack_KillsEnemy_RemovesFromEnemyList()
    {
        var battle = CreateBattle(playerAtk: 20, enemyDef: 0, enemyHp: 1);
        var enemyId = battle.Enemies[0].Id;
        battle.PlayerAttack(enemyId);
        Assert.Empty(battle.Enemies);
    }

    [Fact]
    public void PlayerAttack_InvalidTargetId_ReturnsFalse()
    {
        var battle = CreateBattle();
        var result = battle.PlayerAttack(Guid.NewGuid());
        Assert.False(result);
    }

    [Fact]
    public void PlayerAttack_HighDefEnemy_DealsAtLeastOneDamage()
    {
        // DEF(10) >= ATK(5) → damage formula Max(1, 5-10) = 1
        var battle = CreateBattle(playerAtk: 5, enemyDef: 10, enemyHp: 100);
        var enemy = battle.Enemies[0];
        int before = enemy.Stats.Hp;
        battle.PlayerAttack(enemy.Id);
        Assert.Equal(before - 1, enemy.Stats.Hp);
    }
}
