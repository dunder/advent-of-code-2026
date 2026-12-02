using System.Drawing;
using static Util.InputReader;
using static Util.MathUtil;

namespace Puzzles;

// --- Day 02: Phrase ---
public class Day02
{
    private static int Problem1(string input)
    {
        int current = 0;

        char[] waypoints = ['r','o','y','g','b','v'];

        int count = 0;

        for (int i = 0; i < input.Length; i++)
        {
            char target = input[i];
            do
            {
                count++;
                current++;
            }while (target != waypoints[current % 6]);
        }
        return count;
    }

    private static int Problem2(string input)
    {
        Dictionary<char, int> left = new Dictionary<char, int> {
            ['r'] = 0,
            ['o'] = 0,
            ['y'] = 0,
            ['g'] = 0,
            ['b'] = 0,
            ['v'] = 0,
        };

        int ColorIndex(char color) => color switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => throw new ArgumentOutOfRangeException($"Wrong color: {color}")
        };

        foreach (var c in input)
        {
            left[c] += 1;
        }

        char[] waypoints = ['r','o','y','g','b','v'];

        (int target, int steps) BestTarget(int from)
        {
            int steps = 6;
            while (steps >= 0)
            {
                int check = Mod(from - (6 - steps), 6);
                int colorIndex = check % 6;
                char target = waypoints[colorIndex];
                if (left[target] > 0)
                {
                    return (colorIndex, steps);
                }
                steps--;
            }
            return (waypoints[from % 6], 0);
        }

        int target = 0;
        int count = 0;
        while (left.Values.Any(x => x > 0))
        {
            (target, int steps) = BestTarget(target);
            left[waypoints[target % 6]] -= 1;
            count += steps;
        }

        return count;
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
