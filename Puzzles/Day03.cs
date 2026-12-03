using static Util.InputReader;
using Util;
using System.Data;

namespace Puzzles;

// --- Day 03: Foggy Forest ---
public class Day03
{

    private static HashSet<(int row, int column)> CreateTreeSet(char[,] map)
    {
        HashSet<(int row, int column)> trees = [];

        for (int row = 0; row < map.GetLength(0); row++)
        {
            for (int column = 0; column < map.GetLength(1); column++)
            {
                if (map[row, column] == '#')
                {
                    trees.Add((row, column));
                }
            }
        }

        return trees;
    }

    private static ((int row, int column), (int row, int column)) FindLowerCorners(
        (int row, int column) topLeft,
        (int row, int column) topRight)
    {
        int cd = topRight.column - topLeft.column;
        int rd = topRight.row - topLeft.row;

        var lowerRight = (topRight.row + cd, topRight.column - rd);
        var lowerLeft = (topLeft.row + cd, topLeft.column - rd);

        return (lowerLeft, lowerRight);
    }

    private static int CountSquares(char[,] map,
        Func<HashSet<(int row, int column)>, (int row, int column), IEnumerable<(int row, int column)>> potentialTopRightCorners)
    {
        HashSet<(int row, int column)> trees = CreateTreeSet(map);

        int count = 0;

        foreach (var topLeft in trees.ToList())
        {
            foreach (var topRight in potentialTopRightCorners(trees, topLeft))
            {
                ((int row, int column), (int row, int column)) x = FindLowerCorners(topLeft, topRight);

                if (trees.Contains(x.Item1) && trees.Contains(x.Item2))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static int Problem1(string[] input)
    {
        var topRights = (HashSet<(int row, int column)> trees, (int row, int column) topLeft) =>
            trees.Where(t => t.column > topLeft.column && t.row == topLeft.row);

        return CountSquares(input.ToMap(), topRights);
    }

    private static int Problem2(string[] input)
    {
        var topRights = (HashSet<(int row, int column)> trees, (int row, int column) topLeft) =>
          trees.Where(t => t.column > topLeft.column && t.row >= topLeft.row);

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
