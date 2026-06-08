using RpgGame.Domain.SeedWork;

namespace RpgGame.Domain.Player;

public class InventorySlot : Entity<Guid>
{
    public Guid PlayerId { get; private set; }
    public Guid ItemId { get; private set; }
    public int Quantity { get; private set; }
    public bool IsEquipped { get; private set; }
    public EquipmentSlotType? EquippedSlot { get; private set; }

    private InventorySlot() { }

    public InventorySlot(Guid id, Guid playerId, Guid itemId, int quantity = 1)
    {
        Id = id;
        PlayerId = playerId;
        ItemId = itemId;
        Quantity = quantity;
    }

    public void Equip(EquipmentSlotType slot) { IsEquipped = true; EquippedSlot = slot; }
    public void Unequip() { IsEquipped = false; EquippedSlot = null; }
    public void AddQuantity(int amount) => Quantity += amount;

    public bool ConsumeOne()
    {
        if (Quantity <= 0) return false;
        Quantity--;
        return true;
    }
}
