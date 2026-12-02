using static Util.InputReader;

namespace Puzzles;

// --- Day 02: Fulminating Farmland ---
public class Day02
{
    private const int Waypoints = 6;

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
        return from < to ? to - from : Waypoints - from + to;
    }

    private static int Problem1(string input)
    {
        int current = 0;

        for (int i = 0; i < input.Length; i++)
        {
            char target = input[i];
            int distance = Distance(current % Waypoints, ColorIndex(target));
            current += distance;
        }

        return current;
    }

    private static int Problem2(string input)
    {
        int[] left = new int[Waypoints];

        foreach (var c in input)
        {
            left[ColorIndex(c)] += 1;
        }

        int current = 0;

        for (int i = 0; i < input.Length; i++)
        {
            int distance = Waypoints;
            while (left[(current + distance) % Waypoints] == 0 && distance > 0)
            {
                distance--;
            }
            current += distance;
            left[current % Waypoints] -= 1;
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
