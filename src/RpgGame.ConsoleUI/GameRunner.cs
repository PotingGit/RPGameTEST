using RpgGame.Application.DTOs;
using RpgGame.Application.Interfaces;
using RpgGame.Application.Services;
using RpgGame.ConsoleUI.Battle;
using RpgGame.ConsoleUI.Views;
using RpgGame.Domain.Enemy;
using RpgGame.Domain.Job;
using RpgGame.Domain.Shared;

namespace RpgGame.ConsoleUI;

public class GameRunner(
    PlayerService playerService,
    ShopService shopService,
    InventoryService inventoryService,
    ILevelDataLoader levelLoader,
    IPlayerRepository playerRepo,
    JobService jobService)
{
    private Guid _playerId;

    public async Task RunAsync()
    {
        await ShowTitleScreenAsync();

        while (true)
        {
            var info = await playerService.GetInfoAsync(_playerId);
            int choice = MainMenuView.Show(info.CanChangeJob);

            if (info.CanChangeJob)
            {
                switch (choice)
                {
                    case 0: await SelectAndRunBattleAsync(); break;
                    case 1: await new ShopView(shopService, playerService).ShowAsync(_playerId); break;
                    case 2: await new InventoryView(inventoryService, playerService).ShowAsync(_playerId); break;
                    case 3: await ShowPlayerInfoAsync(); break;
                    case 4: await RunJobChangeAsync(); break;
                    case -1:
                    case 5: Environment.Exit(0); break;
                }
            }
            else
            {
                switch (choice)
                {
                    case 0: await SelectAndRunBattleAsync(); break;
                    case 1: await new ShopView(shopService, playerService).ShowAsync(_playerId); break;
                    case 2: await new InventoryView(inventoryService, playerService).ShowAsync(_playerId); break;
                    case 3: await ShowPlayerInfoAsync(); break;
                    case -1:
                    case 4: Environment.Exit(0); break;
                }
            }
        }
    }

    // ── 標題畫面：手動存讀檔 ──────────────────────────────────────

    private async Task ShowTitleScreenAsync()
    {
        bool hasSave = await playerRepo.ExistsAnyAsync();
        int choice = MainMenuView.ShowTitleScreen(hasSave);

        if (hasSave)
        {
            switch (choice)
            {
                case 0: // 繼續遊戲
                    var existing = await playerRepo.GetDefaultAsync()
                        ?? throw new InvalidOperationException("存檔損毀");
                    _playerId = existing.Id;
                    return;

                case 1: // 新遊戲（覆蓋）
                    await playerRepo.DeleteAllAsync();
                    _playerId = await CreateNewPlayerAsync();
                    return;

                default: // 離開
                    Environment.Exit(0);
                    return;
            }
        }
        else
        {
            switch (choice)
            {
                case 0: // 新遊戲
                    _playerId = await CreateNewPlayerAsync();
                    return;

                default: // 離開
                    Environment.Exit(0);
                    return;
            }
        }
    }

    private async Task<Guid> CreateNewPlayerAsync()
    {
        string name = AskPlayerName();
        var job = JobRegistry.Get("村民");
        var stats = new UnitStats
        {
            MaxHp = 100, Hp = 100,
            PhysicalAtk = job.BaseAtk,
            PhysicalDef = 5,
            AttackRange = job.Attack.Range
        };
        var player = new RpgGame.Domain.Player.Player(Guid.NewGuid(), name, job.Name, stats);
        await playerRepo.AddAsync(player);
        return player.Id;
    }

    private static string AskPlayerName()
    {
        Console.Clear();
        Console.WriteLine("=== 新遊戲 ===");
        Console.Write("請輸入角色名稱（直接 Enter 使用「勇者」）：");
        var name = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(name) ? "勇者" : name;
    }

    // ── 戰鬥 ──────────────────────────────────────────────────────

    private async Task SelectAndRunBattleAsync()
    {
        var info = await playerService.GetInfoAsync(_playerId);
        int levelNumber = MainMenuView.ShowLevelSelect(info.MaxUnlockedLevel);
        if (levelNumber == -1) return;

        var levelData = levelLoader.GetLevel(levelNumber);
        if (levelData == null)
        {
            Console.WriteLine("關卡資料不存在！按任意鍵返回...");
            Console.ReadKey();
            return;
        }

        var playerEntity = await playerRepo.GetByIdAsync(_playerId)
            ?? throw new InvalidOperationException("Player not found");

        var templates = BuildTemplates(levelData);
        var orchestrator = new BattleOrchestrator(playerEntity, templates);

        await new BattleView(orchestrator, inventoryService, _playerId).RunAsync();

        var raw = orchestrator.GetResult();
        var result = new BattleResultDto
        {
            IsVictory = raw.IsVictory,
            HasFled = raw.HasFled,
            GoldEarned = raw.GoldEarned,
            ExpEarned = raw.ExpEarned,
            LevelNumber = levelNumber
        };
        await FinalizeBattleAsync(result);
    }

    private static List<EnemyTemplate> BuildTemplates(LevelDataDto data)
        => data.Enemies.Select(e => new EnemyTemplate
        {
            Name = e.EnemyName,
            Type = e.Type,
            Count = e.Count,
            DropExp = e.Exp,
            DropGold = e.Gold,
            Stats = new UnitStats
            {
                MaxHp = e.Hp, Hp = e.Hp,
                PhysicalAtk = e.Atk, PhysicalDef = e.Def,
                AttackRange = e.Range
            }
        }).ToList();

    private async Task FinalizeBattleAsync(BattleResultDto result)
    {
        Console.Clear();
        if (result.IsVictory)
        {
            Console.WriteLine($"【戰鬥勝利！】第 {result.LevelNumber} 關通關");
            Console.WriteLine($" 獲得: {result.GoldEarned}G  {result.ExpEarned}Exp");
        }
        else if (result.HasFled)
        {
            Console.WriteLine("【逃走成功】溜回了城鎮...");
        }
        else
        {
            Console.WriteLine("【戰鬥失敗】被抬回了城鎮...");
        }

        var before = await playerService.GetInfoAsync(_playerId);
        await playerService.ApplyBattleResultAsync(_playerId, result);
        var after = await playerService.GetInfoAsync(_playerId);

        if (result.IsVictory && after.Level > before.Level)
        {
            Console.WriteLine();
            Console.WriteLine($"★ LEVEL UP！Lv.{before.Level} → Lv.{after.Level} ★");
            Console.WriteLine($"  HP  {before.MaxHp} → {after.MaxHp}");
            Console.WriteLine($"  ATK {before.Atk} → {after.Atk}   DEF {before.Def} → {after.Def}");
        }

        Console.WriteLine("按任意鍵返回...");
        Console.ReadKey();
    }

    // ── 其他 ──────────────────────────────────────────────────────

    private async Task ShowPlayerInfoAsync()
    {
        var info = await playerService.GetInfoAsync(_playerId);
        Console.Clear();
        Console.WriteLine("════════════════════════════════");
        Console.WriteLine("         玩 家 狀 態             ");
        Console.WriteLine("════════════════════════════════");
        Console.WriteLine($" 名字: {info.Name}  Lv.{info.Level} [{info.JobName}]");
        Console.WriteLine($" EXP : {info.CurrentExp} / {info.NextLevelExp}");
        Console.WriteLine($" 金幣: {info.Gold} G");
        Console.WriteLine("────────────────────────────────");
        Console.WriteLine($" HP  : {info.Hp} / {info.MaxHp}");
        Console.WriteLine($" ATK : {info.Atk}   DEF: {info.Def}   Range: {info.AttackRange}");
        Console.WriteLine($" 最高通關: 第 {info.MaxUnlockedLevel - 1} 關");
        Console.WriteLine("════════════════════════════════");
        Console.WriteLine("按任意鍵返回...");
        Console.ReadKey();
    }

    private async Task RunJobChangeAsync()
    {
        var chosenJob = await JobView.ShowAsync(jobService);
        if (chosenJob == null) return;

        bool success = await jobService.ChangeJobAsync(_playerId, chosenJob);
        Console.Clear();
        Console.WriteLine(success ? $"【轉職成功！】你現在是【{chosenJob}】" : "轉職失敗，請確認等級已達 5 級且仍是村民。");
        Console.WriteLine("按任意鍵返回...");
        Console.ReadKey();
    }
}
