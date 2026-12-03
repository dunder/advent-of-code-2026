namespace Util.Tests;

public class PositionTests
{
    [Theory]
    [InlineData(0, 1, 4, 1, 4, 2)]
    [InlineData(-1, 8, 4, 4, 3, 12)]
    public void OperatorPlus(int ar, int ac, int br, int bc, int er, int ec)
    {
        Position a = new Position(ar, ac);
        Position b = new Position(br, bc);

        Position expected = new Position(er, ec);
        Position actual = a + b;

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(7, -1, 5, 3, 2, -4)]
    [InlineData(1, 7, -4, 2, 5, 5)]
    public void OperatorMinus(int ar, int ac, int br, int bc, int er, int ec)
    {
        Position a = new Position(ar, ac);
        Position b = new Position(br, bc);

        Position expected = new Position(er, ec);
        Position actual = a - b;

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(7, 4, 3, 21, 12)]
    [InlineData(7, -4, 2, 14, -8)]
    public void OperatorMultiply(int ar, int ac, int factor, int er, int ec)
    {
        Position a = new Position(ar, ac);

        Position expected = new Position(er, ec);
        Position actual = a * factor;

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(7, 7, -7, -7)]
    [InlineData(-2, 2, 2, -2)]
    public void UnaryMinus(int ar, int ac, int er, int ec)
    {
        Position a = new Position(ar, ac);

        Position expected = new Position(er, ec);
        Position actual = -a;

        Assert.Equal(expected, actual);
    }
}
