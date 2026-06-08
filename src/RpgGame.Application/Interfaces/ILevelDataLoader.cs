using RpgGame.Application.DTOs;

namespace RpgGame.Application.Interfaces;

public interface ILevelDataLoader
{
    LevelDataDto? GetLevel(int levelNumber);
}
