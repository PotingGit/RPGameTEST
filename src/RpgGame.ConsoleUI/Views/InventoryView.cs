using RpgGame.Application.DTOs;
using RpgGame.Application.Services;
using RpgGame.Domain.Item;

namespace RpgGame.ConsoleUI.Views;

public class InventoryView(InventoryService inventoryService, PlayerService playerService)
{
    public async Task ShowAsync(Guid playerId)
    {
        int index = 0;
        string message = "";

        while (true)
        {
            var slots = await inventoryService.GetInventoryAsync(playerId);
            var info = await playerService.GetInfoAsync(playerId);

            Console.Clear();
            Console.WriteLine($"=== 背包  ATK:{info.Atk} DEF:{info.Def} HP:{info.Hp}/{info.MaxHp} ===");
            Console.WriteLine(" Enter使用/裝備  X返回");
            Console.WriteLine("────────────────────────────────");

            if (!slots.Any())
            {
                Console.WriteLine("  (背包是空的)");
            }
            else
            {
                for (int i = 0; i < slots.Count; i++)
                {
                    var s = slots[i];
                    string typeTag = s.Type switch
                    {
                        ItemType.Weapon => "[武器]",
                        ItemType.Armor  => "[防具]",
                        _               => "[消耗]",
                    };
                    string equippedMark = s.IsEquipped ? "★" : " ";
                    string bonus = s.Type switch
                    {
                        ItemType.Weapon => $"+{s.AtkBonus}ATK",
                        ItemType.Armor  => $"+{s.DefBonus}DEF",
                        _               => $"回復{s.HpRestore}HP",
                    };
                    string qty = s.Quantity > 1 ? $"x{s.Quantity}" : "";
                    string line = $"{equippedMark}{typeTag} {s.Name,-10} {bonus} {qty}";
                    Console.WriteLine(i == index ? $"> {line}" : $"  {line}");
                }
            }

            Console.WriteLine("────────────────────────────────");
            if (!string.IsNullOrEmpty(message))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($" {message}");
                Console.ResetColor();
            }

            var key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.UpArrow)   index = Math.Max(0, index - 1);
            if (key == ConsoleKey.DownArrow && slots.Any()) index = Math.Min(slots.Count - 1, index + 1);
            if (key == ConsoleKey.X) break;
            if (key == ConsoleKey.Enter && slots.Any())
            {
                var (_, msg) = await inventoryService.UseItemAsync(playerId, slots[index].SlotId);
                message = msg;
                index = Math.Min(index, Math.Max(0, slots.Count - 2));
            }
        }
    }
}
