using static Util.InputReader;

namespace Puzzles;

// --- Day 01: Dusty Shed ---
public class Day01
{
    private static int Problem1(string[] input)
    {
        var groups = input.Select(int.Parse).GroupBy(x => x);
        var ordered = groups.OrderByDescending(g => g.Count()).ToList();
        return ordered[0].Key * ordered[1].Key * ordered[2].Key;
    }

    private static int Problem2(string[] input)
    {
        var groups = input.Select(int.Parse).GroupBy(x => x);
        var ordered = groups.OrderBy(g => g.Count()).ToList();
        return ordered[0].Key * ordered[1].Key * ordered[2].Key;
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
