namespace RpgGame.ConsoleUI.Views;

public static class MainMenuView
{
    private const int TotalLevels = 5;

    public static int ShowTitleScreen(bool hasSave)
    {
        string[] opts = hasSave
            ? new[] { "繼續遊戲", "新遊戲（覆蓋存檔）", "離開" }
            : new[] { "新遊戲", "離開" };
        return DrawMenu("⚔  RPG Game  ⚔", opts);
    }

    public static int Show(bool canChangeJob = false)
    {
        string[] opts = canChangeJob
            ? new[] { "開始冒險（選關卡）", "商店", "背包", "玩家資訊", "轉職 ★", "離開" }
            : new[] { "開始冒險（選關卡）", "商店", "背包", "玩家資訊", "離開" };
        return DrawMenu("主選單", opts);
    }

    // 回傳 1-based 關卡編號，-1 表示取消
    public static int ShowLevelSelect(int maxUnlocked)
    {
        int index = 0;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== 選擇關卡 ===");
            Console.WriteLine("按 X 返回");
            Console.WriteLine("────────────────────");
            for (int i = 0; i < TotalLevels; i++)
            {
                bool locked = (i + 1) > maxUnlocked;
                string label = locked ? $"第 {i + 1} 關  [鎖定]" : $"第 {i + 1} 關";

                if (locked)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($"  {label}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine(i == index ? $"> {label}" : $"  {label}");
                }
            }

            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.X) return -1;

            if (key == ConsoleKey.UpArrow)
            {
                // 跳過鎖定的關卡往上找
                int next = index - 1;
                while (next >= 0 && (next + 1) > maxUnlocked) next--;
                if (next >= 0) index = next;
            }
            if (key == ConsoleKey.DownArrow)
            {
                int next = index + 1;
                while (next < TotalLevels && (next + 1) > maxUnlocked) next++;
                if (next < TotalLevels) index = next;
            }
            if (key == ConsoleKey.Enter)
            {
                if ((index + 1) > maxUnlocked)
                {
                    // 不應該選到，但防禦一下
                    continue;
                }
                return index + 1;
            }
        }
    }

    public static int DrawMenu(string title, string[] options, string hint = "")
    {
        int index = 0;
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== {title} ===");
            if (!string.IsNullOrEmpty(hint)) Console.WriteLine(hint);
            Console.WriteLine("────────────────────");
            for (int i = 0; i < options.Length; i++)
                Console.WriteLine(i == index ? $"> {options[i]}" : $"  {options[i]}");

            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.UpArrow)   index = Math.Max(0, index - 1);
            if (key == ConsoleKey.DownArrow) index = Math.Min(options.Length - 1, index + 1);
            if (key == ConsoleKey.Enter)     return index;
            if (key == ConsoleKey.X)         return -1;
        }
    }
}
