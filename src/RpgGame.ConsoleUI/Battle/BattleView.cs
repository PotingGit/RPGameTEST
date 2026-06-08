using RpgGame.Application.Services;
using RpgGame.Domain.Item;

namespace RpgGame.ConsoleUI.Battle;

public class BattleView(BattleOrchestrator orchestrator, InventoryService inventoryService, Guid playerId)
{
    public async Task RunAsync()
    {
        while (true)
        {
            var state = orchestrator.GetState();
            if (state.IsOver) break;

            BattleRenderer.Render(state);
            Console.WriteLine(" [1]移動  [2]攻擊  [3]待機  [4]道具  [5]逃走");

            var key = Console.ReadKey(true).Key;
            bool acted = false;
            switch (key)
            {
                case ConsoleKey.D1: acted = DoMove(); break;
                case ConsoleKey.D2: acted = DoAttack(); break;
                case ConsoleKey.D3: acted = true; break;
                case ConsoleKey.D4: acted = await DoItemAsync(); break;
                case ConsoleKey.D5: acted = DoFlee(); break;
            }

            if (!acted) continue;

            var afterPlayer = orchestrator.GetState();
            if (afterPlayer.IsOver) break;

            orchestrator.ExecuteEnemyTurns();
            Thread.Sleep(400);
        }
    }

    private bool DoMove()
    {
        var valid = orchestrator.GetValidMoves();
        if (!valid.Any())
        {
            BattleRenderer.Render(orchestrator.GetState());
            Console.WriteLine(" [無法移動] 沒有可移動的格子");
            Console.WriteLine(" 按任意鍵...");
            Console.ReadKey(true);
            return false;
        }

        var state = orchestrator.GetState();
        int curX = state.PlayerX, curY = state.PlayerY;

        while (true)
        {
            var overlay = valid.Select(p => (p.x, p.y, 'o'))
                               .Append((curX, curY, 'X')).ToList();
            BattleRenderer.Render(state, overlay);
            Console.WriteLine(" WASD/方向鍵移動  Enter確認  X取消");

            var k = Console.ReadKey(true).Key;
            if (k == ConsoleKey.X) return false;
            if (k == ConsoleKey.Enter)
            {
                if (!valid.Contains((curX, curY)))
                {
                    var s = orchestrator.GetState();
                    var ov = valid.Select(p => (p.x, p.y, 'o')).Append((curX, curY, 'X')).ToList();
                    BattleRenderer.Render(s, ov);
                    Console.WriteLine(" [無法移動到此格] 目標格被佔據或超出移動範圍");
                    Console.WriteLine(" 按任意鍵繼續...");
                    Console.ReadKey(true);
                    continue;
                }
                return orchestrator.MovePlayer(curX, curY);
            }

            if (k is ConsoleKey.W or ConsoleKey.UpArrow)    curX--;
            else if (k is ConsoleKey.S or ConsoleKey.DownArrow)  curX++;
            else if (k is ConsoleKey.A or ConsoleKey.LeftArrow)  curY--;
            else if (k is ConsoleKey.D or ConsoleKey.RightArrow) curY++;

            curX = Math.Clamp(curX, 0, state.MapSize - 1);
            curY = Math.Clamp(curY, 0, state.MapSize - 1);
        }
    }

    private bool DoAttack()
    {
        var targets = orchestrator.GetAttackTargets();
        if (!targets.Any())
        {
            BattleRenderer.Render(orchestrator.GetState());
            Console.WriteLine(" [無攻擊目標] 敵人不在攻擊範圍內，請先移動靠近");
            Console.WriteLine(" 按任意鍵...");
            Console.ReadKey(true);
            return false;
        }

        int sel = 0;
        var state = orchestrator.GetState();

        while (true)
        {
            var overlay = targets.Select((t, i) => (t.x, t.y, (char)('1' + i)))
                                 .Append((targets[sel].x, targets[sel].y, 'X')).ToList();
            BattleRenderer.Render(state, overlay);
            Console.WriteLine($" W/S 選目標  Enter攻擊  X取消   [{sel + 1}/{targets.Count}] {targets[sel].name}");

            var k = Console.ReadKey(true).Key;
            if (k == ConsoleKey.X) return false;
            if (k == ConsoleKey.Enter) return orchestrator.AttackTarget(targets[sel].id);
            if (k is ConsoleKey.W or ConsoleKey.UpArrow)    sel = (sel - 1 + targets.Count) % targets.Count;
            if (k is ConsoleKey.S or ConsoleKey.DownArrow)  sel = (sel + 1) % targets.Count;

            state = orchestrator.GetState();
        }
    }

    private async Task<bool> DoItemAsync()
    {
        var slots = await inventoryService.GetInventoryAsync(playerId);
        var consumables = slots.Where(s => s.Type == ItemType.Consumable).ToList();

        if (!consumables.Any())
        {
            var state = orchestrator.GetState();
            BattleRenderer.Render(state);
            Console.WriteLine(" [無消耗品]  按任意鍵...");
            Console.ReadKey(true);
            return false;
        }

        int sel = 0;
        while (true)
        {
            var state = orchestrator.GetState();
            BattleRenderer.Render(state);
            Console.WriteLine(" === 使用道具（X取消）===");
            for (int i = 0; i < consumables.Count; i++)
            {
                var c = consumables[i];
                string line = $"{c.Name,-10} 回復{c.HpRestore}HP  x{c.Quantity}";
                Console.WriteLine(i == sel ? $"> {line}" : $"  {line}");
            }

            var k = Console.ReadKey(true).Key;
            if (k == ConsoleKey.X) return false;
            if (k is ConsoleKey.W or ConsoleKey.UpArrow)   sel = Math.Max(0, sel - 1);
            if (k is ConsoleKey.S or ConsoleKey.DownArrow) sel = Math.Min(consumables.Count - 1, sel + 1);
            if (k == ConsoleKey.Enter)
            {
                var chosen = consumables[sel];
                var (success, hpRestore, _) = await inventoryService.ConsumeForBattleAsync(playerId, chosen.SlotId);
                if (success) orchestrator.HealPlayer(hpRestore);
                return success;
            }
        }
    }

    private bool DoFlee()
    {
        orchestrator.Flee();
        return true;
    }
}
