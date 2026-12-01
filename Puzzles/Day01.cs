using static Util.InputReader;

namespace Puzzles;

// --- Day 01: Dusty Shed ---
public class Day01
{
    private static int Problem1(string[] input)
    {
        return input
            .Select(int.Parse)
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Aggregate(1, (acc, g) => g.Key * acc);
    }

    private static int Problem2(string[] input)
    {
        return input
            .Select(int.Parse)
            .GroupBy(x => x)
            .OrderBy(g => g.Count())
            .Take(3)
            .Aggregate(1, (acc, g) => g.Key * acc);
    }

    [Fact]
    public void FirstStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal(108962172, Problem1(input));
    }

    [Fact]
    public void SecondStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal(7919340, Problem2(input));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void FirstStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal(186276, Problem1(exampleInput));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void SecondStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal(193050, Problem2(exampleInput));
    }
}
