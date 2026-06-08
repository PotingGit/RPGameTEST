using RpgGame.Application.DTOs;
using RpgGame.Application.Interfaces;

namespace RpgGame.Application.Services;

public class ShopService(IPlayerRepository playerRepo, IItemRepository itemRepo)
{
    public async Task<List<ShopItemDto>> GetShopItemsAsync()
    {
        var items = await itemRepo.GetAllAsync();
        return items.Select(i => new ShopItemDto
        {
            ItemId = i.Id,
            Name = i.Name,
            Description = i.Description,
            Price = i.Price,
            Type = i.Type,
            AtkBonus = i.AtkBonus,
            DefBonus = i.DefBonus,
            HpBonus = i.HpBonus,
            HpRestore = i.HpRestore
        }).ToList();
    }

    public async Task<(bool success, string message)> PurchaseAsync(Guid playerId, Guid itemId)
    {
        var player = await playerRepo.GetByIdAsync(playerId);
        var item = await itemRepo.GetByIdAsync(itemId);
        if (player == null || item == null) return (false, "資料錯誤");

        if (!player.SpendGold(item.Price)) return (false, $"金幣不足！需要 {item.Price}G");

        player.AddItem(item.Id);
        await playerRepo.SaveAsync(player);
        return (true, $"購買 {item.Name} 成功！");
    }
}
