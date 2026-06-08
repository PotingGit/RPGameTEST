using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RpgGame.Application.Interfaces;
using RpgGame.Application.Services;
using RpgGame.ConsoleUI;
using RpgGame.Infrastructure.Data;
using RpgGame.Infrastructure.Persistence;
using RpgGame.Infrastructure.Repositories;
using RpgGame.Infrastructure.Seeding;

var services = new ServiceCollection();

services.AddDbContext<RpgDbContext>(opts =>
    opts.UseSqlite("Data Source=rpgame.db"));

services.AddScoped<IPlayerRepository, PlayerRepository>();
services.AddScoped<IItemRepository, ItemRepository>();
services.AddScoped<PlayerService>();
services.AddScoped<ShopService>();
services.AddScoped<InventoryService>();
services.AddSingleton<ILevelDataLoader, JsonLevelDataLoader>();
services.AddScoped<JobService>();
services.AddScoped<GameRunner>();

var sp = services.BuildServiceProvider();

using (var scope = sp.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RpgDbContext>();
    await DbSeeder.SeedAsync(db);
}

using (var scope = sp.CreateScope())
{
    var runner = scope.ServiceProvider.GetRequiredService<GameRunner>();
    await runner.RunAsync();
}
