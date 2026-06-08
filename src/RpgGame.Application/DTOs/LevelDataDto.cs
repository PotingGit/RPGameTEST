namespace RpgGame.Application.DTOs;

public class LevelDataDto
{
    public int LevelNumber { get; set; }
    public List<EnemyTemplateDto> Enemies { get; set; } = new();
}

public class EnemyTemplateDto
{
    public string EnemyName { get; set; } = "";
    public string Type { get; set; } = "Normal";
    public int Count { get; set; } = 1;
    public int Exp { get; set; }
    public int Gold { get; set; }
    public int Hp { get; set; } = 30;
    public int Atk { get; set; } = 10;
    public int Def { get; set; } = 2;
    public int Range { get; set; } = 1;
}
