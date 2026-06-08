using RpgGame.Domain.Player;
using RpgGame.Domain.Shared;

namespace RpgGame.Tests.PlayerTests;

public class PlayerGoldTests
{
    private static Player CreatePlayer() =>
        new(Guid.NewGuid(), "Hero", "村民", new UnitStats { MaxHp = 100, Hp = 100, PhysicalAtk = 10, PhysicalDef = 5 });

    [Fact]
    public void AddGold_PositiveAmount_IncreasesGold()
    {
        var player = CreatePlayer();
        var before = player.Gold;
        player.AddGold(200);
        Assert.Equal(before + 200, player.Gold);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddGold_ZeroOrNegative_GoldUnchanged(int amount)
    {
        var player = CreatePlayer();
        var before = player.Gold;
        player.AddGold(amount);
        Assert.Equal(before, player.Gold);
    }

    [Fact]
    public void SpendGold_SufficientFunds_ReturnsTrueAndDeductsGold()
    {
        var player = CreatePlayer();
        var before = player.Gold;
        var result = player.SpendGold(500);
        Assert.True(result);
        Assert.Equal(before - 500, player.Gold);
    }

    [Fact]
    public void SpendGold_ExactAmount_Succeeds()
    {
        var player = CreatePlayer();
        var result = player.SpendGold(player.Gold);
        Assert.True(result);
        Assert.Equal(0, player.Gold);
    }

    [Fact]
    public void SpendGold_InsufficientFunds_ReturnsFalseAndGoldUnchanged()
    {
        var player = CreatePlayer();
        var before = player.Gold;
        var result = player.SpendGold(before + 1);
        Assert.False(result);
        Assert.Equal(before, player.Gold);
    }
}
