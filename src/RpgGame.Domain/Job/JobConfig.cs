using RpgGame.Domain.Job.Behaviors;

namespace RpgGame.Domain.Job;

public class JobConfig
{
    public string Name { get; init; }
    public IMovementBehavior Movement { get; init; }
    public IAttackBehavior Attack { get; init; }
    public int CritRate { get; init; }
    public int BaseAtk { get; init; }

    public JobConfig(string name, IMovementBehavior move, IAttackBehavior attack, int critRate, int baseAtk = 0)
    {
        Name = name;
        Movement = move;
        Attack = attack;
        CritRate = critRate;
        BaseAtk = baseAtk;
    }
}
