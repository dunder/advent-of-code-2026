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
        long prefix = 100000000000000;


        // Printed the seed for an n 1 - 499 and saw a pattern emerge.
        // From index 60735 and onwards a 200 wide string is repeated and the space between the
        // repeated strings starts with 152 and is increase by 1 for each repeted string

        var seed = context.Seed;
        var n = 1;
        while (n < 500)
        {
            var append = seed.AsSpan(n-1, n).ToString();
            var reversed = Reverse(append);
            seed += reversed;
            n++;
        }

        List<(int a, int b)> pairs = [];

        List<string> lines = [];

        for (int i = 0; i < seed.Length - 200; i+=200)
        {
            string line = seed.AsSpan(i, 200).ToString();
            lines.Add(line);
        }

        // int index = -1;
        // for (int i = 0; i < seed.Length - 200; i++)
        // {
        //     var chunk = seed.AsSpan(i, 200).ToString();
        //     if (seed.IndexOf(chunk, i + 1) >= 0)
        //     {
        //         int nextIndex = seed.IndexOf(chunk, i + 1);
        //         pairs.Add((i, nextIndex - i - 200));
        //         index = i;
        //         continue;
        //     }

        //     if (pairs.Count > 100)
        //     {
        //         break;
        //     }
        // }

        // Printed the seed for an n from 1 to 499 and saw a pattern emerge.
        // From index 60735 and onwards a 200 wide string is repeated and the space between the
        // repeated strings starts with 152 and is increase by 1 for each repeted string

        File.WriteAllLines(@"C:\temp\aoc\seed.txt", lines);

        return seed.AsSpan(context.Start - 1, context.Length).ToString();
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

        Assert.Equal("edebcaac", Problem2(exampleInput));
    }
}
