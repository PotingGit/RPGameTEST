using RpgGame.Domain.Shared;

namespace RpgGame.Tests.SharedTests;

public class GridMathTests
{
    [Fact]
    public void Manhattan_SameCell_ReturnsZero()
    {
        Assert.Equal(0, GridMath.Manhattan(2, 3, 2, 3));
    }

    [Fact]
    public void Manhattan_AdjacentCell_ReturnsOne()
    {
        Assert.Equal(1, GridMath.Manhattan(0, 0, 1, 0));
        Assert.Equal(1, GridMath.Manhattan(0, 0, 0, 1));
    }

    [Fact]
    public void Manhattan_DiagonalCell_ReturnsTwoNotRoot2()
    {
        // Manhattan (0,0)→(1,1) = |1|+|1| = 2; Euclidean = sqrt(2) ≈ 1.41
        Assert.Equal(2, GridMath.Manhattan(0, 0, 1, 1));
    }

    [Theory]
    [InlineData(0, 0, 5)]
    [InlineData(4, 4, 5)]
    [InlineData(0, 4, 5)]
    [InlineData(4, 0, 5)]
    public void InBounds_CornerCells_ReturnsTrue(int x, int y, int size)
    {
        Assert.True(GridMath.InBounds(x, y, size));
    }

    [Theory]
    [InlineData(-1, 0, 5)]
    [InlineData(0, -1, 5)]
    [InlineData(5, 0, 5)]
    [InlineData(0, 5, 5)]
    public void InBounds_OutsideCell_ReturnsFalse(int x, int y, int size)
    {
        Assert.False(GridMath.InBounds(x, y, size));
    }
}
