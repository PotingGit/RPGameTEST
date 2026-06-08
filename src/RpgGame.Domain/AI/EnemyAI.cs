using RpgGame.Domain.Battle;
using RpgGame.Domain.Shared;

namespace RpgGame.Domain.AI;

public class EnemyAI
{
    public void ExecuteTurn(Combatant self, Combatant target, BattleMap map, Action<string> log)
    {
        int dist = GridMath.Manhattan(self.X, self.Y, target.X, target.Y);
        int range = Math.Max(1, self.Stats.AttackRange);

        if (dist <= range)
        {
            int dmg = Math.Max(1, self.Stats.PhysicalAtk - target.Stats.PhysicalDef);
            target.Stats.Hp -= dmg;
            log($"{self.Name} 攻擊 {target.Name}，造成 {dmg} 傷害");
            return;
        }

        var step = BfsNextStep(self.X, self.Y, target.X, target.Y, map);
        if (step is null) return;

        map.Clear(self.X, self.Y);
        self.MoveTo(step.Value.x, step.Value.y);
        map.Occupy(self.X, self.Y, CellType.Enemy);
        log($"{self.Name} 移動至 ({self.X},{self.Y})");
    }

    private static (int x, int y)? BfsNextStep(int sx, int sy, int tx, int ty, BattleMap map)
    {
        if (sx == tx && sy == ty) return null;

        var queue = new Queue<(int x, int y)>();
        var parent = new Dictionary<(int, int), (int, int)>();
        var start = (sx, sy);
        var goal = (tx, ty);

        queue.Enqueue(start);
        parent[start] = start;

        int[] dx = { -1, 1, 0, 0 };
        int[] dy = { 0, 0, -1, 1 };

        while (queue.Count > 0)
        {
            var (cx, cy) = queue.Dequeue();
            if (cx == tx && cy == ty)
            {
                var cur = goal;
                while (parent[cur] != start)
                    cur = parent[cur];
                return map.IsValidEmpty(cur.Item1, cur.Item2) ? cur : null;
            }

            for (int i = 0; i < 4; i++)
            {
                var nx = cx + dx[i];
                var ny = cy + dy[i];
                var next = (nx, ny);
                if (parent.ContainsKey(next)) continue;
                bool isGoal = nx == tx && ny == ty;
                if (!isGoal && !map.IsValidEmpty(nx, ny)) continue;
                parent[next] = (cx, cy);
                queue.Enqueue(next);
            }
        }

        return null;
    }
}
