using RpgGame.Application.Services;
using RpgGame.Domain.Battle;

namespace RpgGame.ConsoleUI.Battle;

public static class BattleRenderer
{
    public static void Render(
        BattleStateDto state,
        IEnumerable<(int x, int y, char symbol)>? overlay = null)
    {
        var overlayMap = new Dictionary<(int, int), char>();
        if (overlay != null)
            foreach (var (x, y, sym) in overlay)
                overlayMap[(x, y)] = sym;

        // Build enemy number lookup: (x,y) → 1-based index
        var enemyAt = new Dictionary<(int, int), int>();
        for (int i = 0; i < state.EnemyInfos.Count; i++)
        {
            var e = state.EnemyInfos[i];
            enemyAt[(e.x, e.y)] = i + 1;
        }

        Console.Clear();
        Console.WriteLine("════════════════════════════════════");
        Console.WriteLine($" {state.PlayerName}  HP:{state.PlayerHp}/{state.PlayerMaxHp}  金:{state.PlayerGold}G");
        Console.WriteLine("════════════════════════════════════");

        for (int x = 0; x < state.MapSize; x++)
        {
            Console.Write("  ");
            for (int y = 0; y < state.MapSize; y++)
            {
                if (overlayMap.TryGetValue((x, y), out var sym))
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write($" {sym} ");
                    Console.ResetColor();
                }
                else
                {
                    var cell = state.Cells.First(c => c.x == x && c.y == y).cell;
                    switch (cell)
                    {
                        case CellType.Player:
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write(" P "); break;
                        case CellType.Enemy:
                            Console.ForegroundColor = ConsoleColor.Red;
                            string label = enemyAt.TryGetValue((x, y), out int idx) ? $"{idx,2} " : " E ";
                            Console.Write(label); break;
                        default:
                            Console.Write(" . "); break;
                    }
                    Console.ResetColor();
                }
            }
            Console.WriteLine();
        }

        // Enemy list
        Console.WriteLine("── 敵人 ──────────────────────────────");
        for (int i = 0; i < state.EnemyInfos.Count; i++)
        {
            var e = state.EnemyInfos[i];
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($" [{i + 1}]");
            Console.ResetColor();
            Console.WriteLine($" {e.name,-10} HP:{e.hp}/{e.maxHp}");
        }

        Console.WriteLine("── 戰鬥記錄 ──────────────────────────");
        foreach (var entry in state.Log.Take(5).Reverse())
            Console.WriteLine(" " + entry);
        Console.WriteLine("──────────────────────────────────────");
    }
}
