using RpgGame.Domain.Item;

namespace RpgGame.Application.DTOs;

public class ShopItemDto
{
    public Guid ItemId { get; init; }
    public string Name { get; init; } = "";
    public string Description { get; init; } = "";
    public int Price { get; init; }
    public ItemType Type { get; init; }
    public int AtkBonus { get; init; }
    public int DefBonus { get; init; }
    public int HpBonus { get; init; }
    public int HpRestore { get; init; }
}
