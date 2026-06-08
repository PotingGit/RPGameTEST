using Microsoft.EntityFrameworkCore;
using RpgGame.Application.Interfaces;
using RpgGame.Domain.Item;
using RpgGame.Infrastructure.Persistence;

namespace RpgGame.Infrastructure.Repositories;

public class ItemRepository(RpgDbContext db) : IItemRepository
{
    public async Task<Item?> GetByIdAsync(Guid id)
        => await db.Items.FirstOrDefaultAsync(i => i.Id == id);

    public async Task<List<Item>> GetAllAsync()
        => await db.Items.ToListAsync();
}
