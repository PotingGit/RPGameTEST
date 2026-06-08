using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RpgGame.Infrastructure.Persistence;

public class DesignTimeFactory : IDesignTimeDbContextFactory<RpgDbContext>
{
    public RpgDbContext CreateDbContext(string[] args)
    {
        var opts = new DbContextOptionsBuilder<RpgDbContext>()
            .UseSqlite("Data Source=rpgame_design.db")
            .Options;
        return new RpgDbContext(opts);
    }
}
