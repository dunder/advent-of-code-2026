using System.Data;
using Util;
using static Util.InputReader;

namespace Puzzles;

// --- Day 10: Phrase ---
public class Day10
{
    private static List<char[,]> ParseRegions(string[] input)
    {
        List<char[,]> regions = [];

        int start = 0;
        foreach (var (line, i) in input.Select((line, i) => (line, i)).Where(x => x.line == ""))
        {
            regions.Add(input[start..i].ToArray().ToMap());
            start = i + 1;
        }

        regions.Add(input[start..].ToMap());

        return regions;
    }

    private static (List<Position> robots, List<Position> shelters) FindItems(char[,] region)
    {
        List<Position> robots = [];
        List<Position> shelters = [];

        for (int row = 0; row < region.GetLength(0); row++)
        {
            for (int column = 0; column < region.GetLength(1); column++)
            {
                if (region[row, column] == '@')
                {
                    robots.Add(new(row, column));
                }
                if (region[row, column] == 'S')
                {
                    shelters.Add(new(row, column));
                }
            }
        }

        return (robots, shelters);
    }

    private static IEnumerable<Position> Neighbors(char[,] region, Position position)
    {
        IEnumerable<(Position position, char value)> adjacent = region.Adjacent(position, AdjacentSelection.Orthogonal);

        var selected = adjacent.Where(x => x.value == '.' || x.value == 'S').Select(x => x.position);
        return selected;
    }

    private static int FewestStepsToShelter(char[,] region, Position start)
    {
        var startState = (start, 0);
        Queue<(Position, int steps)> q = [];
        q.Enqueue(startState);
        HashSet<(Position, int steps)> visited = [startState];

        while (q.Count > 0)
        {
            (Position position, int steps) v = q.Dequeue();
            if (region.Get(v.position) == 'S')
            {
                return v.steps;
            }

            foreach (var neighbor in Neighbors(region, v.position))
            {
                var w = (neighbor, v.steps + 1);

                if (visited.Add(w))
                {
                    q.Enqueue(w);
                }
            }

        }

        return int.MaxValue;
    }

    private static long Problem1(string[] input)
    {
        List<char[,]> regions = ParseRegions(input);

        List<int> minSteps = [];

        foreach (var region in regions)
        {
            int regionSum = 0;

            (List<Position> robots, List<Position> shelters) = FindItems(region);

            foreach (var robot in robots)
            {
                int steps = FewestStepsToShelter(region, robot);
                regionSum += steps;
            }

            minSteps.Add(regionSum);
        }

        return minSteps.Aggregate(1, (long acc, int x) => acc * x);
    }

    private static int Problem2(string[] input)
    {
        return 0;
    }

    [Fact]
    public void FirstStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal(-1, Problem1(input));
    }

    [Fact]
    public void SecondStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal(-1, Problem2(input));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void FirstStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal(48384, Problem1(exampleInput));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void SecondStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal(-1, Problem2(exampleInput));
    }
}
