using RpgGame.Domain.Shared;

namespace RpgGame.Tests.SharedTests;

public class UnitStatsTests
{
    [Fact]
    public void Clone_IndependentCopy_ModifyingCloneDoesNotAffectOriginal()
    {
        var original = new UnitStats { MaxHp = 100, Hp = 80, PhysicalAtk = 10, PhysicalDef = 5 };
        var clone = original.Clone();
        clone.MaxHp = 200;
        clone.Hp = 999;
        clone.PhysicalAtk = 99;
        Assert.Equal(100, original.MaxHp);
        Assert.Equal(80, original.Hp);
        Assert.Equal(10, original.PhysicalAtk);
    }
}
