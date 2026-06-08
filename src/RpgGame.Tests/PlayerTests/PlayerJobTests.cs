using RpgGame.Domain.Player;
using RpgGame.Domain.Shared;

namespace RpgGame.Tests.PlayerTests;

public class PlayerJobTests
{
    private static Player CreatePlayer(string jobName = "村民") =>
        new(Guid.NewGuid(), "Hero", jobName, new UnitStats { MaxHp = 100, Hp = 100, PhysicalAtk = 10, PhysicalDef = 5 });

    // Lv1→2: 100, Lv2→3: 200, Lv3→4: 300, Lv4→5: 400 → total 1000 to reach Level 5
    private static void ReachLevel5(Player player) => player.GainExp(1000);

    // Lv1→2: 100, Lv2→3: 200, Lv3→4: 300 → total 600 to reach Level 4
    private static void ReachLevel4(Player player) => player.GainExp(600);

    [Fact]
    public void CanChangeJob_Level5AndVillager_ReturnsTrue()
    {
        var player = CreatePlayer("村民");
        ReachLevel5(player);
        Assert.Equal(5, player.Level);
        Assert.True(player.CanChangeJob);
    }

    [Fact]
    public void CanChangeJob_Level4_ReturnsFalse()
    {
        var player = CreatePlayer("村民");
        ReachLevel4(player);
        Assert.Equal(4, player.Level);
        Assert.False(player.CanChangeJob);
    }

    [Fact]
    public void CanChangeJob_Level5ButNotVillager_ReturnsFalse()
    {
        var player = CreatePlayer("戰士");
        ReachLevel5(player);
        Assert.Equal(5, player.Level);
        Assert.False(player.CanChangeJob);
    }

    [Fact]
    public void ChangeJob_UpdatesJobNameAndStats()
    {
        var player = CreatePlayer("村民");
        int beforeAtk = player.Stats.PhysicalAtk;
        int beforeRange = player.Stats.AttackRange;
        player.ChangeJob("戰士", atkDelta: 3, rangeDelta: 1);
        Assert.Equal("戰士", player.JobName);
        Assert.Equal(beforeAtk + 3, player.Stats.PhysicalAtk);
        Assert.Equal(beforeRange + 1, player.Stats.AttackRange);
    }
}
