using static Util.InputReader;
using Util;
using System.Data;

namespace Puzzles;

// --- Day 03: Foggy Forest ---
public class Day03
{
    private static int CountSquares(char[,] map)
    {
        var s = map.RenderAsString();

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

        int count = 0;

        foreach (var tree in trees)
        {
            for (int column = tree.column + 1; column < map.GetLength(1); column++)
            {
                if (!trees.Contains((tree.row, column)))
                {
                    continue;
                }

                int gap = column - tree.column;
                int lowerRow = tree.row + gap;

                var lowerLeft = (lowerRow, tree.column);
                var lowerRight = (lowerRow, column);

                if (map.InBounds(lowerLeft) && trees.Contains(lowerLeft) &&
                    map.InBounds(lowerRight) && trees.Contains(lowerRight))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static int CountRotatedSquares(char[,] map)
    {
        var s = map.RenderAsString();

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

        int count = 0;

        foreach (var topLeft in trees.ToList())
        {
            foreach (var topRight in trees.Where(t => t.column > topLeft.column && t.row >= topLeft.row))
            {
                int cd = topRight.column - topLeft.column;
                int rd = topRight.row - topLeft.row;

                var lowerRight = (topRight.row + cd, topRight.column - rd);
                var lowerLeft = (topLeft.row + cd, topLeft.column - rd);

                if (map.InBounds(lowerLeft) && trees.Contains(lowerLeft) &&
                    map.InBounds(lowerRight) && trees.Contains(lowerRight))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static int Problem1(string[] input)
    {
        return CountSquares(input.ToMap());
    }

    private static int Problem2(string[] input)
    {
        return CountRotatedSquares(input.ToMap());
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
