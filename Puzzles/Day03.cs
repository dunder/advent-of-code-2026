using static Util.InputReader;
using Util;

namespace Puzzles;

// --- Day 03: Foggy Forest ---
public class Day03
{

    private static HashSet<Position> CreateTreeSet(char[,] map)
    {
        HashSet<Position> trees = [];

        for (int row = 0; row < map.GetLength(0); row++)
        {
            for (int column = 0; column < map.GetLength(1); column++)
            {
                if (map[row, column] == '#')
                {
                    trees.Add(new (row, column));
                }
            }
        }

        return trees;
    }

    private static (Position lowerLeft, Position lowerRight) FindLowerCorners(Position topLeft, Position topRight)
    {
        int cd = topRight.Column - topLeft.Column;
        int rd = topRight.Row - topLeft.Row;

        Position delta = new (cd, -rd);

        Position lowerRight = topRight + delta;
        Position lowerLeft = topLeft + delta;

        return (lowerLeft, lowerRight);
    }

    private static int CountSquares(char[,] map,
        Func<HashSet<Position>, Position, IEnumerable<Position>> potentialTopRightCorners)
    {
        HashSet<Position> trees = CreateTreeSet(map);

        int count = 0;

        foreach (var topLeft in trees)
        {
            foreach (var topRight in potentialTopRightCorners(trees, topLeft))
            {
                (Position lowerLeft, Position lowerRight) = FindLowerCorners(topLeft, topRight);

                if (trees.Contains(lowerLeft) && trees.Contains(lowerRight))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static int Problem1(string[] input)
    {
        var topRights = (HashSet<Position> trees, Position topLeft) =>
            trees.Where(t => t.Column > topLeft.Column && t.Row == topLeft.Row);

        return CountSquares(input.ToMap(), topRights);
    }

    private static int Problem2(string[] input)
    {
        var topRights = (HashSet<Position> trees, Position topLeft) =>
          trees.Where(t => t.Column > topLeft.Column && t.Row >= topLeft.Row);

        return CountSquares(input.ToMap(), topRights);
    }

    [Fact]
    public void FirstStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal(275, Problem1(input));
    }

    [Fact]
    public void SecondStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal(906, Problem2(input));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void FirstStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal(2, Problem1(exampleInput));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void SecondStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example2");

        Assert.Equal(5, Problem2(exampleInput));
    }
}
