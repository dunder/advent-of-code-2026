using static Util.InputReader;

namespace Puzzles;

// --- Day 11: Sprawling Warehouse ---
public class Day11
{

    private static List<Func<long, long>> ParseInstructions(string[] input)
    {
        List<Func<long, long>> instructions = [];

        foreach (string line in input)
        {
            string[] parts = line.Split(" ");

            bool addition = parts[3] == "+";
            long a = long.Parse(addition ? parts[4] : parts[2]);

            Func<long, long> baseInstruction;

            if (addition)
            {
                baseInstruction = (long acc) => acc + a;
            }
            else
            {
                baseInstruction = (long acc) => a - acc;
            }

            Func<Func<long, long>, long, Func<long, long>> withCondition;
            bool lessThan;
            long b;
            bool hasCondition = parts.Length > 5;
            if (hasCondition)
            {
                lessThan = parts[7] == "<";
                b = long.Parse(parts[8]);
                if (lessThan)
                {
                    withCondition = (Func<long, long> baseInstruction, long b)
                        => (long acc) => acc < b ? baseInstruction(acc) : acc;
                }
                else
                {
                    withCondition = (Func<long, long> baseInstruction , long b)
                        => (long acc) => acc > b ? baseInstruction(acc) : acc;
                }

                instructions.Add(withCondition(baseInstruction, b));
            }
            else
            {
                instructions.Add(baseInstruction);
            }
        }

        return instructions;
    }
    private static long Problem1(string[] input)
    {
        var instructions = ParseInstructions(input);

        long acc = 2026;

        long output = instructions[0](acc);

        foreach (var instruction in instructions)
        {
            acc = instruction(acc);
        }

        return acc;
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

        Assert.Equal(3545, Problem1(exampleInput));
    }

    [Fact]
    [Trait("Category", "Example")]
    public void SecondStarExample()
    {
        var exampleInput = ReadExampleLineInput("Example");

        Assert.Equal(40, Problem2(exampleInput));
    }
}
