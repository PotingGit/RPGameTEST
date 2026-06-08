namespace RpgGame.Domain.Job.Behaviors;

public class WalkMovement : IMovementBehavior
{
    public int Points { get; }
    public WalkMovement(int points) => Points = points;

    public List<(int dx, int dy)> GetOffsets()
    {
        var list = new List<(int, int)>();
        for (int dx = -Points; dx <= Points; dx++)
            for (int dy = -Points; dy <= Points; dy++)
                if (Math.Abs(dx) + Math.Abs(dy) <= Points && !(dx == 0 && dy == 0))
                    list.Add((dx, dy));
        return list;
    }
}
