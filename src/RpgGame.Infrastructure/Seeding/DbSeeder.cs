using Microsoft.EntityFrameworkCore;
using RpgGame.Domain.Item;
using RpgGame.Infrastructure.Persistence;

namespace RpgGame.Infrastructure.Seeding;

public static class DbSeeder
{
    public static async Task SeedAsync(RpgDbContext db)
    {
        try
        {
            await db.Database.ExecuteSqlRawAsync("DELETE FROM __EFMigrationsLock");
        }
        catch { }

        await db.Database.MigrateAsync();

        if (await db.Items.AnyAsync()) return;

        var items = new List<Item>
        {
            new(Guid.Parse("00000001-0000-0000-0000-000000000001"), "生鏽的長劍",  "一把舊劍",     price: 50,   ItemType.Weapon,     atkBonus: 5),
            new(Guid.Parse("00000001-0000-0000-0000-000000000002"), "精鋼巨劍",    "鋒利的重劍",   price: 300,  ItemType.Weapon,     atkBonus: 25),
            new(Guid.Parse("00000001-0000-0000-0000-000000000003"), "傳說之劍",    "散發光芒的劍", price: 1000, ItemType.Weapon,     atkBonus: 100),
            new(Guid.Parse("00000001-0000-0000-0000-000000000004"), "皮革護甲",    "基本防具",     price: 80,   ItemType.Armor,      defBonus: 5),
            new(Guid.Parse("00000001-0000-0000-0000-000000000005"), "鋼鐵護甲",    "堅固的護甲",   price: 400,  ItemType.Armor,      defBonus: 20, hpBonus: 20),
            new(Guid.Parse("00000001-0000-0000-0000-000000000006"), "小型紅水",    "恢復 30 HP",   price: 20,   ItemType.Consumable, hpRestore: 30),
            new(Guid.Parse("00000001-0000-0000-0000-000000000007"), "大型紅水",    "恢復 100 HP",  price: 80,   ItemType.Consumable, hpRestore: 100),
        };

        await db.Items.AddRangeAsync(items);
        await db.SaveChangesAsync();
    }
}
