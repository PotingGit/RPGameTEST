using RpgGame.Domain.Player;
using RpgGame.Domain.Shared;

namespace RpgGame.Tests.PlayerTests;

public class PlayerExpTests
{
    private static Player CreatePlayer() =>
        new(Guid.NewGuid(), "Hero", "村民", new UnitStats { MaxHp = 100, Hp = 100, PhysicalAtk = 10, PhysicalDef = 5 });

    [Fact]
    public void GainExp_BelowThreshold_NoLevelUp()
    {
        var player = CreatePlayer();
        player.GainExp(99);
        Assert.Equal(1, player.Level);
        Assert.Equal(99, player.CurrentExp);
    }

    [Fact]
    public void GainExp_ExactThreshold_LevelsUpOnce()
    {
        // Lv1 needs 1*100=100 exp to level up
        var player = CreatePlayer();
        player.GainExp(100);
        Assert.Equal(2, player.Level);
        Assert.Equal(0, player.CurrentExp);
    }

    [Fact]
    public void GainExp_MultipleThresholds_LevelsUpMultipleTimes()
    {
        // Lv1→2: 100, Lv2→3: 200, total 300 → Level 3
        var player = CreatePlayer();
        player.GainExp(300);
        Assert.Equal(3, player.Level);
    }

    [Fact]
    public void LevelUp_IncreaseStats_MaxHpPlus10_AtkPlus2()
    {
        var player = CreatePlayer();
        int beforeMaxHp = player.Stats.MaxHp;
        int beforeAtk = player.Stats.PhysicalAtk;
        player.GainExp(100);
        Assert.Equal(beforeMaxHp + 10, player.Stats.MaxHp);
        Assert.Equal(beforeAtk + 2, player.Stats.PhysicalAtk);
        Assert.Equal(player.Stats.MaxHp, player.Stats.Hp);
    }
}
