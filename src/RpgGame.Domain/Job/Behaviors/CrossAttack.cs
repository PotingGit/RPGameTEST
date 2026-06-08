namespace RpgGame.Domain.Job.Behaviors;

public class CrossAttack : IAttackBehavior
{
    public int Range { get; }
    public CrossAttack(int range) => Range = range;

    public List<(int dx, int dy)> GetOffsets()
    {
        var list = new List<(int, int)>();
        for (int i = 1; i <= Range; i++)
        {
            list.Add((0, i)); list.Add((0, -i));
            list.Add((i, 0)); list.Add((-i, 0));
        }
        return list;
    }
}
