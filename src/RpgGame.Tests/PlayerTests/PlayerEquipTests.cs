using RpgGame.Domain.Player;
using RpgGame.Domain.Shared;

namespace RpgGame.Tests.PlayerTests;

public class PlayerEquipTests
{
    private static Player CreatePlayer() =>
        new(Guid.NewGuid(), "Hero", "村民", new UnitStats { MaxHp = 100, Hp = 100, PhysicalAtk = 10, PhysicalDef = 5 });

    [Fact]
    public void EquipItem_ValidWeapon_IncreasesAtk()
    {
        var player = CreatePlayer();
        player.AddItem(Guid.NewGuid());
        var slotId = player.Inventory[0].Id;
        int beforeAtk = player.Stats.PhysicalAtk;
        var result = player.EquipItem(slotId, EquipmentSlotType.Weapon, atkBonus: 5, defBonus: 0, hpBonus: 0);
        Assert.True(result);
        Assert.Equal(beforeAtk + 5, player.Stats.PhysicalAtk);
    }

    [Fact]
    public void EquipItem_ReplacesSameSlot_OldItemUnequipped()
    {
        var player = CreatePlayer();
        player.AddItem(Guid.NewGuid()); // weapon1
        player.AddItem(Guid.NewGuid()); // weapon2
        var slot1Id = player.Inventory[0].Id;
        var slot2Id = player.Inventory[1].Id;
        player.EquipItem(slot1Id, EquipmentSlotType.Weapon, 5, 0, 0);
        player.EquipItem(slot2Id, EquipmentSlotType.Weapon, 3, 0, 0);
        var slot1 = player.Inventory.First(s => s.Id == slot1Id);
        var slot2 = player.Inventory.First(s => s.Id == slot2Id);
        Assert.False(slot1.IsEquipped);
        Assert.True(slot2.IsEquipped);
    }

    [Fact]
    public void UnequipSlot_ValidSlot_DecreasesStats()
    {
        var player = CreatePlayer();
        player.AddItem(Guid.NewGuid());
        var slotId = player.Inventory[0].Id;
        player.EquipItem(slotId, EquipmentSlotType.Weapon, 5, 0, 0);
        int afterEquip = player.Stats.PhysicalAtk;
        player.UnequipSlot(EquipmentSlotType.Weapon, 5, 0, 0);
        Assert.Equal(afterEquip - 5, player.Stats.PhysicalAtk);
    }

    [Fact]
    public void EquipItem_InvalidSlotId_ReturnsFalse()
    {
        var player = CreatePlayer();
        var result = player.EquipItem(Guid.NewGuid(), EquipmentSlotType.Weapon, 5, 0, 0);
        Assert.False(result);
    }
}
