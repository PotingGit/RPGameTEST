using RpgGame.Domain.Item;

namespace RpgGame.Application.Interfaces;

public interface IItemRepository
{
    Task<Item?> GetByIdAsync(Guid id);
    Task<List<Item>> GetAllAsync();
}
