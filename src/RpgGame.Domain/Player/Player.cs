using RpgGame.Domain.SeedWork;
using RpgGame.Domain.Shared;

namespace RpgGame.Domain.Player;

public class Player : AggregateRoot<Guid>
{
    public string Name { get; private set; } = "";
    public int Level { get; private set; } = 1;
    public int CurrentExp { get; private set; }
    public int Gold { get; private set; } = 1000;
    public string JobName { get; private set; } = "";
    public UnitStats Stats { get; private set; } = new();
    public int MaxUnlockedLevel { get; private set; } = 1;

    private readonly List<InventorySlot> _inventory = new();
    public IReadOnlyList<InventorySlot> Inventory => _inventory.AsReadOnly();

    private Player() { }

    // EF Core 用：從外部載入已持久化的 InventorySlot 清單
    internal void LoadInventory(IEnumerable<InventorySlot> slots)
    {
        _inventory.Clear();
        _inventory.AddRange(slots);
    }

    public Player(Guid id, string name, string jobName, UnitStats stats)
    {
        Id = id;
        Name = name;
        JobName = jobName;
        Stats = stats;
    }

    // --- 金幣 ---
    public void AddGold(int amount) { if (amount > 0) Gold += amount; }

    public bool SpendGold(int amount)
    {
        if (amount > Gold) return false;
        Gold -= amount;
        return true;
    }

    // --- 背包 ---
    public void AddItem(Guid itemId)
    {
        var existing = _inventory.FirstOrDefault(s => s.ItemId == itemId && !s.IsEquipped);
        if (existing != null)
            existing.AddQuantity(1);
        else
            _inventory.Add(new InventorySlot(Guid.NewGuid(), Id, itemId));
    }

    public bool RemoveSlot(Guid slotId)
    {
        var slot = _inventory.FirstOrDefault(s => s.Id == slotId);
        if (slot == null) return false;
        _inventory.Remove(slot);
        return true;
    }

    // --- 裝備 ---
    // Application 層負責查詢 Item 的數值，再呼叫此方法
    public bool EquipItem(Guid slotId, EquipmentSlotType slot, int atkBonus, int defBonus, int hpBonus)
    {
        var target = _inventory.FirstOrDefault(s => s.Id == slotId);
        if (target == null) return false;

        // 先卸下同 slot 的舊裝備
        var current = _inventory.FirstOrDefault(s => s.IsEquipped && s.EquippedSlot == slot);
        current?.Unequip();

        target.Equip(slot);
        Stats.PhysicalAtk += atkBonus;
        Stats.PhysicalDef += defBonus;
        Stats.MaxHp += hpBonus;
        Stats.Hp = Math.Min(Stats.Hp, Stats.MaxHp);
        return true;
    }

    public void UnequipSlot(EquipmentSlotType slot, int atkBonus, int defBonus, int hpBonus)
    {
        var current = _inventory.FirstOrDefault(s => s.IsEquipped && s.EquippedSlot == slot);
        if (current == null) return;
        current.Unequip();
        Stats.PhysicalAtk -= atkBonus;
        Stats.PhysicalDef -= defBonus;
        Stats.MaxHp -= hpBonus;
    }

    public bool ConsumeItem(Guid slotId)
    {
        var slot = _inventory.FirstOrDefault(s => s.Id == slotId);
        if (slot == null || !slot.ConsumeOne()) return false;
        if (slot.Quantity == 0) _inventory.Remove(slot);
        return true;
    }

    public bool UseConsumable(Guid slotId, int hpRestore)
    {
        var slot = _inventory.FirstOrDefault(s => s.Id == slotId);
        if (slot == null || !slot.ConsumeOne()) return false;
        if (slot.Quantity == 0) _inventory.Remove(slot);
        Stats.Hp = Math.Min(Stats.MaxHp, Stats.Hp + hpRestore);
        return true;
    }

    // --- 經驗 / 升等 ---
    public void GainExp(int amount)
    {
        CurrentExp += amount;
        int needed = Level * 100;
        while (CurrentExp >= needed)
        {
            Level++;
            CurrentExp -= needed;
            needed = Level * 100;
            LevelUp();
        }
    }

    private void LevelUp()
    {
        Stats.MaxHp += 10;
        Stats.Hp = Stats.MaxHp;
        Stats.PhysicalAtk += 2;
    }

    public void RestoreHp() => Stats.Hp = Stats.MaxHp;

    public void UnlockNextLevel(int beatenLevel)
    {
        if (beatenLevel >= MaxUnlockedLevel)
            MaxUnlockedLevel = beatenLevel + 1;
    }

    public bool CanChangeJob => Level >= 5 && JobName == "村民";

    public void ChangeJob(string jobName, int atkDelta, int rangeDelta)
    {
        JobName = jobName;
        Stats.PhysicalAtk += atkDelta;
        Stats.AttackRange += rangeDelta;
    }
}
