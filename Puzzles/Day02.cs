using static Util.InputReader;

namespace Puzzles;

// --- Day 02: Fulminating Farmland ---
public class Day02
{
    private static char[] waypoints = ['r','o','y','g','b','v'];

    private static int ColorIndex(char color) => color switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => throw new ArgumentOutOfRangeException($"Wrong color: {color}")
        };

    private static int Distance(int from, int to)
    {
        return from < to ? to - from : waypoints.Length - from + to;
    }

    private static int Problem1(string input)
    {
        int current = 0;

        for (int i = 0; i < input.Length; i++)
        {
            char target = input[i];
            int distance = Distance(current % waypoints.Length, ColorIndex(target));
            current += distance;
        }

        return current;
    }

    private static int Problem2(string input)
    {
        Dictionary<int, int> left = new Dictionary<int, int> {
            [0] = 0,
            [1] = 0,
            [2] = 0,
            [3] = 0,
            [4] = 0,
            [5] = 0,
        };

        foreach (var c in input)
        {
            left[ColorIndex(c)] += 1;
        }

        int DistanceToBestTarget(int from)
        {
            int target = from + waypoints.Length;

            while (target > from && left[target % waypoints.Length] == 0)
            {
                target -= 1;
            }

            return target - from;
        }

        int current = 0;

        while (left.Values.Any(x => x > 0))
        {
            int distance = DistanceToBestTarget(current);
            current += distance;
            left[current % waypoints.Length] -= 1;
        }

        return current;
    }

    [Fact]
    public void FirstStarTest()
    {
        var input = ReadInput();

        Assert.Equal(3544, Problem1(input));
    }

    [Fact]
    public void SecondStarTest()
    {
        var input = ReadInput();

        Assert.Equal(5683, Problem2(input));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void FirstStarExample()
    {
        var exampleInput = ReadExampleInput("Example");

        Assert.Equal(16, Problem1(exampleInput));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void SecondStarExample()
    {
        var exampleInput = ReadExampleInput("Example2");

        Assert.Equal(32, Problem2(exampleInput));
    }
}
