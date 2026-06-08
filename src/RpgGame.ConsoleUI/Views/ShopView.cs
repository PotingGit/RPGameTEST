using RpgGame.Application.DTOs;
using RpgGame.Application.Services;
using RpgGame.Domain.Item;

namespace RpgGame.ConsoleUI.Views;

public class ShopView(ShopService shopService, PlayerService playerService)
{
    public async Task ShowAsync(Guid playerId)
    {
        int index = 0;
        string message = "";

        while (true)
        {
            var items = await shopService.GetShopItemsAsync();
            var info = await playerService.GetInfoAsync(playerId);

            Console.Clear();
            Console.WriteLine($"=== 商店  (持有: {info.Gold}G) ===");
            Console.WriteLine(" Enter購買  X返回");
            Console.WriteLine("────────────────────────────────");

            for (int i = 0; i < items.Count; i++)
            {
                var it = items[i];
                string bonus = it.Type switch
                {
                    ItemType.Weapon => $"+{it.AtkBonus}ATK",
                    ItemType.Armor  => $"+{it.DefBonus}DEF +{it.HpBonus}HP",
                    _               => $"回復{it.HpRestore}HP",
                };
                string line = $"{it.Name,-12} {it.Price,5}G  {bonus}";
                Console.WriteLine(i == index ? $"> {line}" : $"  {line}");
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
            if (key == ConsoleKey.DownArrow) index = Math.Min(items.Count - 1, index + 1);
            if (key == ConsoleKey.X) break;
            if (key == ConsoleKey.Enter && items.Count > 0)
            {
                var (_, msg) = await shopService.PurchaseAsync(playerId, items[index].ItemId);
                message = msg;
            }
        }
    }
}
