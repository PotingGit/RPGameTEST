using RpgGame.Domain.SeedWork;

namespace RpgGame.Domain.Item;

public class Item : AggregateRoot<Guid>
{
    public string Name { get; private set; } = "";
    public string Description { get; private set; } = "";
    public int Price { get; private set; }
    public ItemType Type { get; private set; }
    public int AtkBonus { get; private set; }
    public int DefBonus { get; private set; }
    public int HpBonus { get; private set; }
    public int HpRestore { get; private set; }

    private Item() { }

    public Item(Guid id, string name, string description, int price, ItemType type,
        int atkBonus = 0, int defBonus = 0, int hpBonus = 0, int hpRestore = 0)
    {
        Id = id;
        Name = name;
        Description = description;
        Price = price;
        Type = type;
        AtkBonus = atkBonus;
        DefBonus = defBonus;
        HpBonus = hpBonus;
        HpRestore = hpRestore;
    }
}
