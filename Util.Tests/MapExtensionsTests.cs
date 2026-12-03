namespace Util.Tests;

public class MapExtensionsTests
{
    [Fact]
    public void ToMapOnSimple4x3GetsCorrectDimensions()
    {
        string[] exampleInput =
        [
            "123",
            "456",
            "789",
            "ABC",
        ];

        char[,] map = exampleInput.ToMap();

        Assert.Equal(4, map.GetLength(0));
        Assert.Equal(3, map.GetLength(1));
    }

    [Theory]
    [InlineData(0, 0, '1')]
    [InlineData(0, 1, '2')]
    [InlineData(0, 2, '3')]
    [InlineData(1, 0, '4')]
    [InlineData(1, 1, '5')]
    [InlineData(1, 2, '6')]
    [InlineData(2, 0, '7')]
    [InlineData(2, 1, '8')]
    [InlineData(2, 2, '9')]
    [InlineData(3, 0, 'A')]
    [InlineData(3, 1, 'B')]
    [InlineData(3, 2, 'C')]
    public void ToMapReadsContentIntoCorrectPositions(int row, int column, char expected)
    {
        string[] exampleInput =
        [
            "123",
            "456",
            "789",
            "ABC",
        ];

        char[,] map = exampleInput.ToMap();

        Assert.Equal(expected, map[row, column]);
    }

    [Fact]
    public void RenderAsStringRoundTripsToMapInput()
    {
        string[] exampleInput =
        [
            "123",
            "456",
            "789",
            "ABC",
        ];

        string expected = string.Join(Environment.NewLine, exampleInput);

        char[,] map = exampleInput.ToMap();

        string actual = map.RenderAsString();

        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(2, 2, new char[] {'5', '6', '8', 'B', 'C'})]
    [InlineData(1, 1, new char[] {'1', '2', '3', '4', '6', '7', '8', '9'})]
    public void AdjacentValuesDefault(int row, int column, char[] expected)
    {
        string[] exampleInput =
        [
            "123",
            "456",
            "789",
            "ABC",
        ];

        char[,] map = exampleInput.ToMap();

        char[] adjacent = map.AdjacentValues(row, column).ToArray();
        char[] adjacentPosition = map.AdjacentValues(new (row, column)).ToArray();

        Assert.Equal(expected.Order(), adjacent.Order());
        Assert.Equal(expected.Order(), adjacentPosition.Order());
    }

    [Theory]
    [InlineData(AdjacentSelection.Orthogonal, 0, 0, new char[] {'2', '4'})]
    [InlineData(AdjacentSelection.Orthogonal, 0, 2, new char[] {'2', '6'})]
    [InlineData(AdjacentSelection.Orthogonal, 3, 0, new char[] {'7', 'B'})]
    [InlineData(AdjacentSelection.Orthogonal, 3, 2, new char[] {'9', 'B'})]
    [InlineData(AdjacentSelection.Orthogonal, 1, 0, new char[] {'1', '5', '7'})]
    [InlineData(AdjacentSelection.Orthogonal, 2, 2, new char[] {'6', '8', 'C'})]
    [InlineData(AdjacentSelection.Orthogonal, 1, 1, new char[] {'2', '4', '6', '8'})]
    [InlineData(AdjacentSelection.Diagonal, 0, 0, new char[] {'5'})]
    [InlineData(AdjacentSelection.Diagonal, 0, 2, new char[] {'5'})]
    [InlineData(AdjacentSelection.Diagonal, 3, 0, new char[] {'8'})]
    [InlineData(AdjacentSelection.Diagonal, 3, 2, new char[] {'8'})]
    [InlineData(AdjacentSelection.Diagonal, 1, 0, new char[] {'2', '8'})]
    [InlineData(AdjacentSelection.Diagonal, 2, 2, new char[] {'5', 'B'})]
    [InlineData(AdjacentSelection.Diagonal, 1, 1, new char[] {'1', '3', '7', '9'})]
    [InlineData(AdjacentSelection.All, 0, 0, new char[] {'2', '4', '5'})]
    [InlineData(AdjacentSelection.All, 0, 2, new char[] {'2', '5', '6'})]
    [InlineData(AdjacentSelection.All, 3, 0, new char[] {'7', '8', 'B'})]
    [InlineData(AdjacentSelection.All, 3, 2, new char[] {'8', '9', 'B'})]
    [InlineData(AdjacentSelection.All, 1, 0, new char[] {'1', '2', '5', '7', '8'})]
    [InlineData(AdjacentSelection.All, 2, 2, new char[] {'5', '6', '8', 'B', 'C'})]
    [InlineData(AdjacentSelection.All, 1, 1, new char[] {'1', '2', '3', '4', '6', '7', '8', '9'})]
    public void AdjacentValuesSelection(AdjacentSelection selection, int row, int column, char[] expected)
    {
        string[] exampleInput =
        [
            "123",
            "456",
            "789",
            "ABC",
        ];

        char[,] map = exampleInput.ToMap();

        IEnumerable<char> adjacent = map.AdjacentValues(row, column, selection);
        IEnumerable<char> adjacentPosition = map.AdjacentValues(new (row, column), selection);

        Assert.Equal(expected.Order(), adjacent.Order());
        Assert.Equal(expected.Order(), adjacentPosition.Order());
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(0, 2, true)]
    [InlineData(1, 0, true)]
    [InlineData(1, 1, true)]
    [InlineData(2, 1, true)]
    [InlineData(3, 0, true)]
    [InlineData(3, 2, true)]
    [InlineData(3, 3, false)]
    [InlineData(-1, 0, false)]
    [InlineData(-1, -1, false)]
    [InlineData(0, -1, false)]
    [InlineData(4, 0, false)]
    [InlineData(4, 3, false)]
    public void InBoundsWhenValuesInsideOrOutsideMap(int row, int column, bool expected)
    {
        string[] exampleInput =
        [
            "###",
            "..#",
            "..#",
            "..#",
        ];

        char[,] map = exampleInput.ToMap();

        bool actual = map.InBounds(row, column);
        bool actualPosition = map.InBounds(new Position(row, column));

        Assert.Equal(expected, actual);
        Assert.Equal(expected, actualPosition);
    }
}
