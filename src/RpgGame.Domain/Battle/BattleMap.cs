using RpgGame.Domain.Shared;

namespace RpgGame.Domain.Battle;

public enum CellType { Empty, Player, Enemy }

public class BattleMap
{
    private readonly CellType[,] _cells;
    public int Size { get; }

    public BattleMap(int size)
    {
        Size = size;
        _cells = new CellType[size, size];
    }

    public CellType Get(int x, int y) => _cells[x, y];
    public bool IsOccupied(int x, int y) => _cells[x, y] != CellType.Empty;
    public bool IsInBounds(int x, int y) => GridMath.InBounds(x, y, Size);
    public bool IsValidEmpty(int x, int y) => IsInBounds(x, y) && !IsOccupied(x, y);

    public void Occupy(int x, int y, CellType type) => _cells[x, y] = type;
    public void Clear(int x, int y) => _cells[x, y] = CellType.Empty;
}
