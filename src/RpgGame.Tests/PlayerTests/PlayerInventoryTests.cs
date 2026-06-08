using RpgGame.Domain.Player;
using RpgGame.Domain.Shared;

namespace RpgGame.Tests.PlayerTests;

public class PlayerInventoryTests
{
    private static Player CreatePlayer() =>
        new(Guid.NewGuid(), "Hero", "村民", new UnitStats { MaxHp = 100, Hp = 50, PhysicalAtk = 10, PhysicalDef = 5 });

    [Fact]
    public void AddItem_NewItem_CreatesNewSlot()
    {
        var player = CreatePlayer();
        var itemId = Guid.NewGuid();
        player.AddItem(itemId);
        Assert.Single(player.Inventory);
        Assert.Equal(itemId, player.Inventory[0].ItemId);
        Assert.Equal(1, player.Inventory[0].Quantity);
    }

    [Fact]
    public void AddItem_SameItemTwice_StacksQuantity()
    {
        var player = CreatePlayer();
        var itemId = Guid.NewGuid();
        player.AddItem(itemId);
        player.AddItem(itemId);
        Assert.Single(player.Inventory);
        Assert.Equal(2, player.Inventory[0].Quantity);
    }

    [Fact]
    public void UseConsumable_ValidSlot_RestoresHpAndDecreasesQty()
    {
        var player = CreatePlayer(); // Hp=50, MaxHp=100
        var itemId = Guid.NewGuid();
        player.AddItem(itemId);
        player.AddItem(itemId); // Qty=2
        var slotId = player.Inventory[0].Id;
        var result = player.UseConsumable(slotId, 30);
        Assert.True(result);
        Assert.Equal(80, player.Stats.Hp);
        Assert.Equal(1, player.Inventory[0].Quantity);
    }

    [Fact]
    public void UseConsumable_LastInStack_RemovesSlot()
    {
        var player = CreatePlayer();
        var itemId = Guid.NewGuid();
        player.AddItem(itemId); // Qty=1
        var slotId = player.Inventory[0].Id;
        var result = player.UseConsumable(slotId, 10);
        Assert.True(result);
        Assert.Empty(player.Inventory);
    }

    [Fact]
    public void UseConsumable_InvalidSlotId_ReturnsFalse()
    {
        var player = CreatePlayer();
        var result = player.UseConsumable(Guid.NewGuid(), 10);
        Assert.False(result);
    }
}
