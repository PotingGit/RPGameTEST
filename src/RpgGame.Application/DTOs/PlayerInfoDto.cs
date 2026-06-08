namespace RpgGame.Application.DTOs;

public class PlayerInfoDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = "";
    public int Level { get; init; }
    public int CurrentExp { get; init; }
    public int NextLevelExp { get; init; }
    public int Gold { get; init; }
    public string JobName { get; init; } = "";
    public int Hp { get; init; }
    public int MaxHp { get; init; }
    public int Atk { get; init; }
    public int Def { get; init; }
    public int AttackRange { get; init; }
    public int MaxUnlockedLevel { get; init; }
    public bool CanChangeJob { get; init; }
}
