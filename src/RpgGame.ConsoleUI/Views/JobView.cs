using RpgGame.Application.Services;

namespace RpgGame.ConsoleUI.Views;

public static class JobView
{
    public static async Task<string?> ShowAsync(JobService jobService)
    {
        var jobs = jobService.GetAvailableJobs();
        int index = 0;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== 轉職 ===");
            Console.WriteLine("按 X 取消");
            Console.WriteLine("────────────────────");

            for (int i = 0; i < jobs.Count; i++)
            {
                var j = jobs[i];
                string line = $"{j.Name}  ATK+{j.BaseAtk}  Range:{j.Range}  Crit:{j.CritRate}%  {j.Description}";
                Console.WriteLine(i == index ? $"> {line}" : $"  {line}");
            }

            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.X) return null;
            if (key == ConsoleKey.UpArrow)   index = Math.Max(0, index - 1);
            if (key == ConsoleKey.DownArrow) index = Math.Min(jobs.Count - 1, index + 1);
            if (key == ConsoleKey.Enter)
            {
                Console.Clear();
                Console.WriteLine($"確認轉職為【{jobs[index].Name}】？(Enter 確認 / X 取消)");
                var confirm = Console.ReadKey(true).Key;
                if (confirm == ConsoleKey.Enter) return jobs[index].Name;
            }
        }
    }
}
