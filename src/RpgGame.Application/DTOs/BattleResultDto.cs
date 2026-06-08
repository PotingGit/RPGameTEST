namespace RpgGame.Application.DTOs;

public class BattleResultDto
{
    public bool IsVictory { get; init; }
    public bool HasFled { get; init; }
    public int GoldEarned { get; init; }
    public int ExpEarned { get; init; }
    public int LevelNumber { get; init; }
}
