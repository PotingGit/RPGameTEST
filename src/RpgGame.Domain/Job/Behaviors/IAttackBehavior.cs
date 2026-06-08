namespace RpgGame.Domain.Job.Behaviors;

public interface IAttackBehavior
{
    int Range { get; }
    List<(int dx, int dy)> GetOffsets();
}
