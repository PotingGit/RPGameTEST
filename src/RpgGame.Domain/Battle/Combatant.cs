using RpgGame.Domain.SeedWork;
using RpgGame.Domain.Shared;

namespace RpgGame.Domain.Battle;

public class Combatant : Entity<Guid>
{
    public string Name { get; }
    public UnitStats Stats { get; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public bool IsEnemy { get; }
    public int DropGold { get; private set; }
    public int DropExp { get; private set; }

    public Combatant(Guid id, string name, UnitStats stats, int x, int y, bool isEnemy)
    {
        Id = id;
        Name = name;
        Stats = stats;
        X = x;
        Y = y;
        IsEnemy = isEnemy;
    }

    public void MoveTo(int x, int y) { X = x; Y = y; }
    public void SetDrops(int gold, int exp) { DropGold = gold; DropExp = exp; }
}
