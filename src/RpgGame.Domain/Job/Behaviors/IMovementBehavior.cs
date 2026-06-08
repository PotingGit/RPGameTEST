namespace RpgGame.Domain.Job.Behaviors;

public interface IMovementBehavior
{
    int Points { get; }
    List<(int dx, int dy)> GetOffsets();
}
