using RpgGame.Application.DTOs;
using RpgGame.Application.Interfaces;
using RpgGame.Domain.Item;
using RpgGame.Domain.Player;

namespace RpgGame.Application.Services;

public class InventoryService(IPlayerRepository playerRepo, IItemRepository itemRepo)
{
    public async Task<List<InventoryItemDto>> GetInventoryAsync(Guid playerId)
    {
        var player = await playerRepo.GetByIdAsync(playerId) ?? throw new InvalidOperationException();
        var result = new List<InventoryItemDto>();

        foreach (var slot in player.Inventory)
        {
            var item = await itemRepo.GetByIdAsync(slot.ItemId);
            if (item == null) continue;
            result.Add(ToDto(slot, item));
        }
        return result;
    }

    public async Task<(bool success, string message)> UseItemAsync(Guid playerId, Guid slotId)
    {
        var player = await playerRepo.GetByIdAsync(playerId) ?? throw new InvalidOperationException();
        var slot = player.Inventory.FirstOrDefault(s => s.Id == slotId);
        if (slot == null) return (false, "找不到物品");

        var item = await itemRepo.GetByIdAsync(slot.ItemId);
        if (item == null) return (false, "物品資料遺失");

        if (item.Type == ItemType.Weapon || item.Type == ItemType.Armor)
        {
            if (slot.IsEquipped) return (false, $"{item.Name} 已裝備中");

            var equipSlot = item.Type == ItemType.Weapon ? EquipmentSlotType.Weapon : EquipmentSlotType.Armor;

            // 先卸下同槽位的舊裝備
            var current = player.Inventory.FirstOrDefault(s => s.IsEquipped && s.EquippedSlot == equipSlot);
            if (current != null)
            {
                var oldItem = await itemRepo.GetByIdAsync(current.ItemId);
                if (oldItem != null)
                    player.UnequipSlot(equipSlot, oldItem.AtkBonus, oldItem.DefBonus, oldItem.HpBonus);
            }

            player.EquipItem(slotId, equipSlot, item.AtkBonus, item.DefBonus, item.HpBonus);
            await playerRepo.SaveAsync(player);
            return (true, $"裝備了 {item.Name}");
        }

        if (item.Type == ItemType.Consumable)
        {
            if (player.Stats.Hp >= player.Stats.MaxHp) return (false, "HP 已滿");
            player.UseConsumable(slotId, item.HpRestore);
            await playerRepo.SaveAsync(player);
            return (true, $"使用 {item.Name}，恢復 {item.HpRestore} HP");
        }

        return (false, "無法使用此物品");
    }

    public async Task<(bool success, int hpRestore, string itemName)> ConsumeForBattleAsync(Guid playerId, Guid slotId)
    {
        var player = await playerRepo.GetByIdAsync(playerId) ?? throw new InvalidOperationException();
        var slot = player.Inventory.FirstOrDefault(s => s.Id == slotId);
        if (slot == null) return (false, 0, "");

        var item = await itemRepo.GetByIdAsync(slot.ItemId);
        if (item == null) return (false, 0, "");
        if (item.Type != ItemType.Consumable) return (false, 0, "");

        player.ConsumeItem(slotId);
        await playerRepo.SaveAsync(player);
        return (true, item.HpRestore, item.Name);
    }

    private static InventoryItemDto ToDto(Domain.Player.InventorySlot slot, Domain.Item.Item item) => new()
    {
        SlotId = slot.Id,
        ItemId = item.Id,
        Name = item.Name,
        Description = item.Description,
        Type = item.Type,
        AtkBonus = item.AtkBonus,
        DefBonus = item.DefBonus,
        HpBonus = item.HpBonus,
        HpRestore = item.HpRestore,
        Quantity = slot.Quantity,
        IsEquipped = slot.IsEquipped,
        EquippedSlot = slot.EquippedSlot
    };
}
