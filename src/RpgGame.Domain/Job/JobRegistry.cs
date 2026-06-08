using RpgGame.Domain.Job.Behaviors;

namespace RpgGame.Domain.Job;

public static class JobRegistry
{
    private static readonly IMovementBehavior NormalWalk = new WalkMovement(2);
    private static readonly IMovementBehavior FastWalk = new WalkMovement(3);
    private static readonly IAttackBehavior Melee1 = new CrossAttack(1);
    private static readonly IAttackBehavior Range2 = new CrossAttack(2);
    private static readonly IAttackBehavior Range3 = new CrossAttack(3);

    public static readonly IReadOnlyDictionary<string, JobConfig> All = new Dictionary<string, JobConfig>
    {
        { "村民",   new JobConfig("村民",   NormalWalk, Melee1, critRate: 0,  baseAtk: 10) },
        { "戰士",   new JobConfig("戰士",   NormalWalk, Melee1, critRate: 10, baseAtk: 15) },
        { "弓箭手", new JobConfig("弓箭手", NormalWalk, Range3, critRate: 5,  baseAtk: 12) },
        { "盜賊",   new JobConfig("盜賊",   FastWalk,   Melee1, critRate: 8,  baseAtk: 13) },
        { "教官",   new JobConfig("教官",   NormalWalk, Range2, critRate: 12, baseAtk: 14) },
    };

    public static JobConfig Get(string name)
        => All.TryGetValue(name, out var j) ? j : All["村民"];
}
