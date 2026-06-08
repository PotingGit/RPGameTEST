namespace RpgGame.Domain.Shared;

public static class GridMath
{
    public static int Manhattan(int x1, int y1, int x2, int y2)
        => Math.Abs(x1 - x2) + Math.Abs(y1 - y2);

    public static bool InBounds(int x, int y, int size)
        => x >= 0 && x < size && y >= 0 && y < size;
}
