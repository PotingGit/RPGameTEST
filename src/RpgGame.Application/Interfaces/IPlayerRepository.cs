using RpgGame.Domain.Player;

namespace RpgGame.Application.Interfaces;

public interface IPlayerRepository
{
    Task<Player?> GetByIdAsync(Guid id);
    Task<Player?> GetDefaultAsync();
    Task SaveAsync(Player player);
    Task AddAsync(Player player);
    Task<bool> ExistsAnyAsync();
    Task DeleteAllAsync();
}
