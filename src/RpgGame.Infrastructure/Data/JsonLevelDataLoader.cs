using System.Text.Json;
using RpgGame.Application.DTOs;
using RpgGame.Application.Interfaces;

namespace RpgGame.Infrastructure.Data;

public class JsonLevelDataLoader : ILevelDataLoader
{
    private readonly List<LevelDataDto> _cache;

    public JsonLevelDataLoader()
    {
        _cache = Load();
    }

    public LevelDataDto? GetLevel(int levelNumber)
        => _cache.FirstOrDefault(l => l.LevelNumber == levelNumber);

    private static List<LevelDataDto> Load()
    {
        // 先找執行檔旁邊，再往上找 Data/levels.json
        var candidates = new[]
        {
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "levels.json"),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "levels.json"),
        };

        var path = candidates.FirstOrDefault(File.Exists);
        if (path == null) return new();

        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<List<LevelDataDto>>(File.ReadAllText(path), opts) ?? new();
    }
}
