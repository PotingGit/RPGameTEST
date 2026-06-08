using RpgGame.Domain.Shared;

namespace RpgGame.Domain.Enemy;

public class EnemyTemplate
{
    public string Name { get; init; } = "";
    public string Type { get; init; } = "Normal";
    public int Count { get; init; } = 1;
    public int DropExp { get; init; }
    public int DropGold { get; init; }
    public UnitStats Stats { get; init; } = new();
}
