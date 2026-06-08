namespace RpgGame.Domain.Shared;

public class UnitStats
{
    public int MaxHp { get; set; }
    public int Hp { get; set; }
    public int PhysicalAtk { get; set; }
    public int PhysicalDef { get; set; }
    public int MagicAtk { get; set; }
    public int MagicDef { get; set; }
    public int AttackRange { get; set; }

    public UnitStats Clone() => new()
    {
        MaxHp = MaxHp, Hp = Hp,
        PhysicalAtk = PhysicalAtk, PhysicalDef = PhysicalDef,
        MagicAtk = MagicAtk, MagicDef = MagicDef,
        AttackRange = AttackRange
    };
}
