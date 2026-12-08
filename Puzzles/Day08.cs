using static Util.InputReader;

namespace Puzzles;


// --- Day 08: Word Pass ---
public class Day08
{
    private readonly record struct PasswordContext(string Seed, int Start, int Length);

    public static string Reverse(string s)
    {
        char[] charArray = s.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }

    private static PasswordContext Parse(string[] input)
    {
        var seed = input[0].Split(":", StringSplitOptions.TrimEntries)[1];
        var start = input[1].Split(":", StringSplitOptions.TrimEntries)[1];
        var length = input[2].Split(":", StringSplitOptions.TrimEntries)[1];

        return new PasswordContext(seed, int.Parse(start), int.Parse(length));
    }

    private static string Problem1(string[] input)
    {
        PasswordContext context = Parse(input);

        var seed = context.Seed;
        var n = 1;
        while (seed.Length < (context.Start + context.Length))
        {
            var append = seed.AsSpan(n-1, n).ToString();
            var reversed = Reverse(append);
            seed += reversed;
            n++;
        }

        return seed.AsSpan(context.Start - 1, context.Length).ToString();
    }

    private static string Problem2(string[] input)
    {
        PasswordContext context = Parse(input);

        return "";
    }

    [Fact]
    public void FirstStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal("mhsvkpmhfdvksdpm", Problem1(input));
    }

    [Fact]
    public void SecondStarTest()
    {
        var input = ReadLineInput();

        Assert.Equal("-", Problem2(input));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void FirstStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal("dceacbed", Problem1(exampleInput));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void SecondStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal("-", Problem2(exampleInput));
    }
}
