using RpgGame.Domain.Item;
using RpgGame.Domain.Player;

namespace RpgGame.Application.DTOs;

public class InventoryItemDto
{
    public Guid SlotId { get; init; }
    public Guid ItemId { get; init; }
    public string Name { get; init; } = "";
    public string Description { get; init; } = "";
    public ItemType Type { get; init; }
    public int AtkBonus { get; init; }
    public int DefBonus { get; init; }
    public int HpBonus { get; init; }
    public int HpRestore { get; init; }
    public int Quantity { get; init; }
    public bool IsEquipped { get; init; }
    public EquipmentSlotType? EquippedSlot { get; init; }
}
